using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class PharmacyEndpoints
{
    public static void MapPharmacyEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/pharmacies")
            .RequireAuthorization();

        // Get pharmacy by ID - only accessible by the pharmacy owner
        group.MapGet("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;

            if (roleTypeClaim != "Pharmacy" || string.IsNullOrEmpty(pharmacyIdClaim))
            {
                return Results.Forbid();
            }

            var currentPharmacyId = long.Parse(pharmacyIdClaim);
            if (currentPharmacyId != id)
            {
                return Results.Forbid();
            }

            var pharmacy = await db.Pharmacies.FindAsync(id);
            if (pharmacy == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(pharmacy);
        });

        // Get current pharmacy - only accessible by pharmacy owner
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
            var pharmacy = await db.Pharmacies.FindAsync(pharmacyId);
            if (pharmacy == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(pharmacy);
        });

        // Update pharmacy - only accessible by pharmacy owner
        group.MapPut("/", async (UpdatePharmacyDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;

            if (roleTypeClaim != "Pharmacy" || string.IsNullOrEmpty(pharmacyIdClaim))
            {
                return Results.Forbid();
            }

            var pharmacyId = long.Parse(pharmacyIdClaim);
            var pharmacy = await db.Pharmacies.FindAsync(pharmacyId);
            if (pharmacy == null)
            {
                return Results.NotFound();
            }

            pharmacy.Name = dto.Name ?? pharmacy.Name;
            pharmacy.PharmacistName = dto.PharmacistName ?? pharmacy.PharmacistName;
            // Location update would require special handling for Point type

            await db.SaveChangesAsync();

            return Results.Ok(pharmacy);
        });
    }
}

public class UpdatePharmacyDto
{
    public string? Name { get; set; }
    public string? PharmacistName { get; set; }
}
