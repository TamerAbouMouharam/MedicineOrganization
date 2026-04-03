using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class MeasurementDefinitionEndpoints
{
    public static void MapMeasurementDefinitionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/measurement-definitions")
            .RequireAuthorization();

        // Get all measurement definitions - accessible by both pharmacy and patient
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var measurementDefinitions = await db.MeasurementDefinitions.ToListAsync();
            return Results.Ok(measurementDefinitions);
        });

        // Get measurement definition by ID - accessible by both pharmacy and patient
        group.MapGet("/{id:guid}", async (Guid id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var measurementDefinition = await db.MeasurementDefinitions.FindAsync(id);
            if (measurementDefinition == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(measurementDefinition);
        });

        // Create measurement definition - Pharmacy only
        group.MapPost("/", async (CreateMeasurementDefinitionDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var measurementDefinition = new MeasurementDefinition
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Unit = dto.Unit
            };

            db.MeasurementDefinitions.Add(measurementDefinition);
            await db.SaveChangesAsync();

            return Results.Created($"/api/measurement-definitions/{measurementDefinition.Id}", measurementDefinition);
        })
        .RequireAuthorization("PharmacyOnly");

        // Update measurement definition - Pharmacy only
        group.MapPut("/{id:guid}", async (Guid id, UpdateMeasurementDefinitionDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var measurementDefinition = await db.MeasurementDefinitions.FindAsync(id);
            if (measurementDefinition == null)
            {
                return Results.NotFound();
            }

            measurementDefinition.Name = dto.Name ?? measurementDefinition.Name;
            measurementDefinition.Unit = dto.Unit ?? measurementDefinition.Unit;

            await db.SaveChangesAsync();

            return Results.Ok(measurementDefinition);
        })
        .RequireAuthorization("PharmacyOnly");

        // Delete measurement definition - Pharmacy only
        group.MapDelete("/{id:guid}", async (Guid id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var measurementDefinition = await db.MeasurementDefinitions.FindAsync(id);
            if (measurementDefinition == null)
            {
                return Results.NotFound();
            }

            db.MeasurementDefinitions.Remove(measurementDefinition);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PharmacyOnly");
    }
}

public class CreateMeasurementDefinitionDto
{
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
}

public class UpdateMeasurementDefinitionDto
{
    public string? Name { get; set; }
    public string? Unit { get; set; }
}
