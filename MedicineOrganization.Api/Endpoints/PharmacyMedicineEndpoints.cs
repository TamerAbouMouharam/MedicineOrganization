using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class PharmacyMedicineEndpoints
{
    public static void MapPharmacyMedicineEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/pharmacy-medicines")
            .RequireAuthorization();

        // Get all pharmacy medicines for current pharmacy - Pharmacy only
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;

            if (roleTypeClaim != "Pharmacy" || string.IsNullOrEmpty(pharmacyIdClaim))
            {
                return Results.Forbid();
            }

            var pharmacyId = long.Parse(pharmacyIdClaim);
            var pharmacyMedicines = await db.PharmacyMedicines
                .Include(pm => pm.Medicine)
                .Where(pm => pm.PharmacyId == pharmacyId)
                .ToListAsync();
            
            return Results.Ok(pharmacyMedicines);
        });

        // Get pharmacy medicine by ID - Pharmacy only (must belong to their pharmacy)
        group.MapGet("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;

            if (roleTypeClaim != "Pharmacy" || string.IsNullOrEmpty(pharmacyIdClaim))
            {
                return Results.Forbid();
            }

            var pharmacyId = long.Parse(pharmacyIdClaim);
            var pharmacyMedicine = await db.PharmacyMedicines
                .Include(pm => pm.Medicine)
                .FirstOrDefaultAsync(pm => pm.Id == id && pm.PharmacyId == pharmacyId);
            
            if (pharmacyMedicine == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(pharmacyMedicine);
        });

        // Create pharmacy medicine - Pharmacy only
        group.MapPost("/", async (CreatePharmacyMedicineDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;

            if (roleTypeClaim != "Pharmacy" || string.IsNullOrEmpty(pharmacyIdClaim))
            {
                return Results.Forbid();
            }

            var pharmacyId = long.Parse(pharmacyIdClaim);
            
            // Check if the combination already exists
            var existing = await db.PharmacyMedicines
                .FirstOrDefaultAsync(pm => pm.PharmacyId == pharmacyId && pm.MedicineId == dto.MedicineId);
            
            if (existing != null)
            {
                return Results.Conflict("Medicine already exists in pharmacy inventory");
            }

            var pharmacyMedicine = new PharmacyMedicine
            {
                Id = dto.Id,
                PharmacyId = pharmacyId,
                MedicineId = dto.MedicineId,
                Quantity = dto.Quantity
            };

            db.PharmacyMedicines.Add(pharmacyMedicine);
            await db.SaveChangesAsync();

            return Results.Created($"/api/pharmacy-medicines/{pharmacyMedicine.Id}", pharmacyMedicine);
        })
        .RequireAuthorization("PharmacyOnly");

        // Update pharmacy medicine quantity - Pharmacy only
        group.MapPut("/{id:long}", async (long id, UpdatePharmacyMedicineDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;

            if (roleTypeClaim != "Pharmacy" || string.IsNullOrEmpty(pharmacyIdClaim))
            {
                return Results.Forbid();
            }

            var pharmacyId = long.Parse(pharmacyIdClaim);
            var pharmacyMedicine = await db.PharmacyMedicines
                .FirstOrDefaultAsync(pm => pm.Id == id && pm.PharmacyId == pharmacyId);
            
            if (pharmacyMedicine == null)
            {
                return Results.NotFound();
            }

            if (dto.Quantity.HasValue)
            {
                pharmacyMedicine.Quantity = dto.Quantity.Value;
            }

            await db.SaveChangesAsync();

            return Results.Ok(pharmacyMedicine);
        })
        .RequireAuthorization("PharmacyOnly");

        // Delete pharmacy medicine - Pharmacy only
        group.MapDelete("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;

            if (roleTypeClaim != "Pharmacy" || string.IsNullOrEmpty(pharmacyIdClaim))
            {
                return Results.Forbid();
            }

            var pharmacyId = long.Parse(pharmacyIdClaim);
            var pharmacyMedicine = await db.PharmacyMedicines
                .FirstOrDefaultAsync(pm => pm.Id == id && pm.PharmacyId == pharmacyId);
            
            if (pharmacyMedicine == null)
            {
                return Results.NotFound();
            }

            db.PharmacyMedicines.Remove(pharmacyMedicine);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PharmacyOnly");
    }
}

public class CreatePharmacyMedicineDto
{
    public long Id { get; set; }
    public long MedicineId { get; set; }
    public long Quantity { get; set; }
}

public class UpdatePharmacyMedicineDto
{
    public long? Quantity { get; set; }
}
