using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class MedicineEndpoints
{
    public static void MapMedicineEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/medicines")
            .RequireAuthorization();

        // Get all medicines - accessible by both pharmacy and patient
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var medicines = await db.Medicines.Include(m => m.Factory).ToListAsync();
            return Results.Ok(medicines);
        });

        // Get medicine by ID - accessible by both pharmacy and patient
        group.MapGet("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var medicine = await db.Medicines.Include(m => m.Factory).FirstOrDefaultAsync(m => m.Id == id);
            if (medicine == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(medicine);
        });

        // Create medicine - Pharmacy only
        group.MapPost("/", async (CreateMedicineDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var medicine = new Medicine
            {
                Id = dto.Id,
                Name = dto.Name,
                BuyPrice = dto.BuyPrice,
                SellPrice = dto.SellPrice,
                PharmaceuticalForm = dto.PharmaceuticalForm,
                Box = dto.Box,
                Capacity = dto.Capacity,
                CapacityMetric = dto.CapacityMetric,
                FactoryId = dto.FactoryId
            };

            db.Medicines.Add(medicine);
            await db.SaveChangesAsync();

            return Results.Created($"/api/medicines/{medicine.Id}", medicine);
        })
        .RequireAuthorization("PharmacyOnly");

        // Update medicine - Pharmacy only
        group.MapPut("/{id:long}", async (long id, UpdateMedicineDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var medicine = await db.Medicines.FindAsync(id);
            if (medicine == null)
            {
                return Results.NotFound();
            }

            medicine.Name = dto.Name ?? medicine.Name;
            medicine.BuyPrice = dto.BuyPrice ?? medicine.BuyPrice;
            medicine.SellPrice = dto.SellPrice ?? medicine.SellPrice;
            medicine.PharmaceuticalForm = dto.PharmaceuticalForm ?? medicine.PharmaceuticalForm;
            medicine.Box = dto.Box ?? medicine.Box;
            medicine.Capacity = dto.Capacity ?? medicine.Capacity;
            medicine.CapacityMetric = dto.CapacityMetric ?? medicine.CapacityMetric;
            medicine.FactoryId = dto.FactoryId ?? medicine.FactoryId;

            await db.SaveChangesAsync();

            return Results.Ok(medicine);
        })
        .RequireAuthorization("PharmacyOnly");

        // Delete medicine - Pharmacy only
        group.MapDelete("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var medicine = await db.Medicines.FindAsync(id);
            if (medicine == null)
            {
                return Results.NotFound();
            }

            db.Medicines.Remove(medicine);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PharmacyOnly");
    }
}

public class CreateMedicineDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal BuyPrice { get; set; }
    public decimal SellPrice { get; set; }
    public string PharmaceuticalForm { get; set; } = string.Empty;
    public long Box { get; set; }
    public double Capacity { get; set; }
    public string CapacityMetric { get; set; } = string.Empty;
    public long FactoryId { get; set; }
}

public class UpdateMedicineDto
{
    public string? Name { get; set; }
    public decimal? BuyPrice { get; set; }
    public decimal? SellPrice { get; set; }
    public string? PharmaceuticalForm { get; set; }
    public long? Box { get; set; }
    public double? Capacity { get; set; }
    public string? CapacityMetric { get; set; }
    public long? FactoryId { get; set; }
}
