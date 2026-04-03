using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class ChemicalEndpoints
{
    public static void MapChemicalEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/chemicals")
            .RequireAuthorization();

        // Get all chemicals - accessible by both pharmacy and patient
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var chemicals = await db.Chemicals.ToListAsync();
            return Results.Ok(chemicals);
        });

        // Get chemical by ID - accessible by both pharmacy and patient
        group.MapGet("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var chemical = await db.Chemicals.FindAsync(id);
            if (chemical == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(chemical);
        });

        // Create chemical - Pharmacy only
        group.MapPost("/", async (CreateChemicalDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var chemical = new Chemical
            {
                Id = dto.Id,
                FormalName = dto.FormalName,
                CommercialName = dto.CommercialName
            };

            db.Chemicals.Add(chemical);
            await db.SaveChangesAsync();

            return Results.Created($"/api/chemicals/{chemical.Id}", chemical);
        })
        .RequireAuthorization("PharmacyOnly");

        // Update chemical - Pharmacy only
        group.MapPut("/{id:long}", async (long id, UpdateChemicalDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var chemical = await db.Chemicals.FindAsync(id);
            if (chemical == null)
            {
                return Results.NotFound();
            }

            chemical.FormalName = dto.FormalName ?? chemical.FormalName;
            chemical.CommercialName = dto.CommercialName ?? chemical.CommercialName;

            await db.SaveChangesAsync();

            return Results.Ok(chemical);
        })
        .RequireAuthorization("PharmacyOnly");

        // Delete chemical - Pharmacy only
        group.MapDelete("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var chemical = await db.Chemicals.FindAsync(id);
            if (chemical == null)
            {
                return Results.NotFound();
            }

            db.Chemicals.Remove(chemical);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PharmacyOnly");
    }
}

public class CreateChemicalDto
{
    public long Id { get; set; }
    public string FormalName { get; set; } = string.Empty;
    public string CommercialName { get; set; } = string.Empty;
}

public class UpdateChemicalDto
{
    public string? FormalName { get; set; }
    public string? CommercialName { get; set; }
}
