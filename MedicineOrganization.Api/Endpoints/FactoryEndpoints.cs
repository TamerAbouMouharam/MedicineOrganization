using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class FactoryEndpoints
{
    public static void MapFactoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/factories")
            .RequireAuthorization();

        // Get all factories - accessible by both pharmacy and patient
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var factories = await db.Factories.ToListAsync();
            return Results.Ok(factories);
        });

        // Get factory by ID - accessible by both pharmacy and patient
        group.MapGet("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var factory = await db.Factories.FindAsync(id);
            if (factory == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(factory);
        });

        // Create factory - Pharmacy only
        group.MapPost("/", async (CreateFactoryDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var factory = new Factory
            {
                Id = dto.Id,
                Name = dto.Name
            };

            db.Factories.Add(factory);
            await db.SaveChangesAsync();

            return Results.Created($"/api/factories/{factory.Id}", factory);
        })
        .RequireAuthorization("PharmacyOnly");

        // Update factory - Pharmacy only
        group.MapPut("/{id:long}", async (long id, UpdateFactoryDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var factory = await db.Factories.FindAsync(id);
            if (factory == null)
            {
                return Results.NotFound();
            }

            factory.Name = dto.Name ?? factory.Name;

            await db.SaveChangesAsync();

            return Results.Ok(factory);
        })
        .RequireAuthorization("PharmacyOnly");

        // Delete factory - Pharmacy only
        group.MapDelete("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var factory = await db.Factories.FindAsync(id);
            if (factory == null)
            {
                return Results.NotFound();
            }

            db.Factories.Remove(factory);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PharmacyOnly");
    }
}

public class CreateFactoryDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class UpdateFactoryDto
{
    public string? Name { get; set; }
}
