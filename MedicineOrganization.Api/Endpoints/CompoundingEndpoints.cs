using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class CompoundingEndpoints
{
    public static void MapCompoundingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/compoundings")
            .RequireAuthorization();

        // Get all compoundings - accessible by both pharmacy and patient
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var compoundings = await db.Compoundings
                .Include(c => c.Medicine)
                .Include(c => c.Chemical)
                .ToListAsync();
            return Results.Ok(compoundings);
        });

        // Get compounding by ID - accessible by both pharmacy and patient
        group.MapGet("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var compounding = await db.Compoundings
                .Include(c => c.Medicine)
                .Include(c => c.Chemical)
                .FirstOrDefaultAsync(c => c.Id == id);
            
            if (compounding == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(compounding);
        });

        // Create compounding - Pharmacy only
        group.MapPost("/", async (CreateCompoundingDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var compounding = new Compounding
            {
                Id = dto.Id,
                MedicineId = dto.MedicineId,
                ChemicalId = dto.ChemicalId,
                Quantity = dto.Quantity
            };

            db.Compoundings.Add(compounding);
            await db.SaveChangesAsync();

            return Results.Created($"/api/compoundings/{compounding.Id}", compounding);
        })
        .RequireAuthorization("PharmacyOnly");

        // Update compounding - Pharmacy only
        group.MapPut("/{id:long}", async (long id, UpdateCompoundingDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var compounding = await db.Compoundings.FindAsync(id);
            if (compounding == null)
            {
                return Results.NotFound();
            }

            compounding.MedicineId = dto.MedicineId ?? compounding.MedicineId;
            compounding.ChemicalId = dto.ChemicalId ?? compounding.ChemicalId;
            compounding.Quantity = dto.Quantity ?? compounding.Quantity;

            await db.SaveChangesAsync();

            return Results.Ok(compounding);
        })
        .RequireAuthorization("PharmacyOnly");

        // Delete compounding - Pharmacy only
        group.MapDelete("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var compounding = await db.Compoundings.FindAsync(id);
            if (compounding == null)
            {
                return Results.NotFound();
            }

            db.Compoundings.Remove(compounding);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PharmacyOnly");
    }
}

public class CreateCompoundingDto
{
    public long Id { get; set; }
    public long MedicineId { get; set; }
    public long ChemicalId { get; set; }
    public double Quantity { get; set; }
}

public class UpdateCompoundingDto
{
    public long? MedicineId { get; set; }
    public long? ChemicalId { get; set; }
    public double? Quantity { get; set; }
}
