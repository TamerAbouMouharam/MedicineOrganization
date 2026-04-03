using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class SymptomDefinitionEndpoints
{
    public static void MapSymptomDefinitionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/symptom-definitions")
            .RequireAuthorization();

        // Get all symptom definitions - accessible by both pharmacy and patient
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var symptomDefinitions = await db.SymptomDefinitions.ToListAsync();
            return Results.Ok(symptomDefinitions);
        });

        // Get symptom definition by ID - accessible by both pharmacy and patient
        group.MapGet("/{id:guid}", async (Guid id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var symptomDefinition = await db.SymptomDefinitions.FindAsync(id);
            if (symptomDefinition == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(symptomDefinition);
        });

        // Create symptom definition - Pharmacy only
        group.MapPost("/", async (CreateSymptomDefinitionDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var symptomDefinition = new SymptomDefinition
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Description = dto.Description,
                Icon = dto.Icon
            };

            db.SymptomDefinitions.Add(symptomDefinition);
            await db.SaveChangesAsync();

            return Results.Created($"/api/symptom-definitions/{symptomDefinition.Id}", symptomDefinition);
        })
        .RequireAuthorization("PharmacyOnly");

        // Update symptom definition - Pharmacy only
        group.MapPut("/{id:guid}", async (Guid id, UpdateSymptomDefinitionDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var symptomDefinition = await db.SymptomDefinitions.FindAsync(id);
            if (symptomDefinition == null)
            {
                return Results.NotFound();
            }

            symptomDefinition.Name = dto.Name ?? symptomDefinition.Name;
            symptomDefinition.Description = dto.Description ?? symptomDefinition.Description;
            symptomDefinition.Icon = dto.Icon ?? symptomDefinition.Icon;

            await db.SaveChangesAsync();

            return Results.Ok(symptomDefinition);
        })
        .RequireAuthorization("PharmacyOnly");

        // Delete symptom definition - Pharmacy only
        group.MapDelete("/{id:guid}", async (Guid id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var symptomDefinition = await db.SymptomDefinitions.FindAsync(id);
            if (symptomDefinition == null)
            {
                return Results.NotFound();
            }

            db.SymptomDefinitions.Remove(symptomDefinition);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PharmacyOnly");
    }
}

public class CreateSymptomDefinitionDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}

public class UpdateSymptomDefinitionDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Icon { get; set; }
}
