using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class SymptomMeasurementEndpoints
{
    public static void MapSymptomMeasurementEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/symptom-measurements")
            .RequireAuthorization();

        // Get all symptom measurements - accessible by both pharmacy and patient
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var symptomMeasurements = await db.SymptomMeasurements
                .Include(sm => sm.SymptomDefinition)
                .Include(sm => sm.MeasurementDefinition)
                .ToListAsync();
            
            return Results.Ok(symptomMeasurements);
        });

        // Get symptom measurement by ID - accessible by both pharmacy and patient
        group.MapGet("/{id:guid}", async (Guid id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy" && roleTypeClaim != "Patient")
            {
                return Results.Forbid();
            }

            var symptomMeasurement = await db.SymptomMeasurements
                .Include(sm => sm.SymptomDefinition)
                .Include(sm => sm.MeasurementDefinition)
                .FirstOrDefaultAsync(sm => sm.Id == id);
            
            if (symptomMeasurement == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(symptomMeasurement);
        });

        // Create symptom measurement - Pharmacy only
        group.MapPost("/", async (CreateSymptomMeasurementDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var symptomMeasurement = new SymptomMeasurement
            {
                Id = Guid.NewGuid(),
                SymptomId = dto.SymptomId,
                MeasurementId = dto.MeasurementId,
                MaxValue = dto.MaxValue,
                MinValue = dto.MinValue,
                MeanValue = dto.MeanValue
            };

            db.SymptomMeasurements.Add(symptomMeasurement);
            await db.SaveChangesAsync();

            return Results.Created($"/api/symptom-measurements/{symptomMeasurement.Id}", symptomMeasurement);
        })
        .RequireAuthorization("PharmacyOnly");

        // Update symptom measurement - Pharmacy only
        group.MapPut("/{id:guid}", async (Guid id, UpdateSymptomMeasurementDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var symptomMeasurement = await db.SymptomMeasurements.FindAsync(id);
            if (symptomMeasurement == null)
            {
                return Results.NotFound();
            }

            if (dto.SymptomId.HasValue)
            {
                symptomMeasurement.SymptomId = dto.SymptomId.Value;
            }
            if (dto.MeasurementId.HasValue)
            {
                symptomMeasurement.MeasurementId = dto.MeasurementId.Value;
            }
            if (dto.MaxValue != null)
            {
                symptomMeasurement.MaxValue = dto.MaxValue;
            }
            if (dto.MinValue != null)
            {
                symptomMeasurement.MinValue = dto.MinValue;
            }
            if (dto.MeanValue != null)
            {
                symptomMeasurement.MeanValue = dto.MeanValue;
            }

            await db.SaveChangesAsync();

            return Results.Ok(symptomMeasurement);
        })
        .RequireAuthorization("PharmacyOnly");

        // Delete symptom measurement - Pharmacy only
        group.MapDelete("/{id:guid}", async (Guid id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;

            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var symptomMeasurement = await db.SymptomMeasurements.FindAsync(id);
            if (symptomMeasurement == null)
            {
                return Results.NotFound();
            }

            db.SymptomMeasurements.Remove(symptomMeasurement);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PharmacyOnly");
    }
}

public class CreateSymptomMeasurementDto
{
    public Guid SymptomId { get; set; }
    public Guid MeasurementId { get; set; }
    public string MaxValue { get; set; } = string.Empty;
    public string MinValue { get; set; } = string.Empty;
    public string MeanValue { get; set; } = string.Empty;
}

public class UpdateSymptomMeasurementDto
{
    public Guid? SymptomId { get; set; }
    public Guid? MeasurementId { get; set; }
    public string? MaxValue { get; set; }
    public string? MinValue { get; set; }
    public string? MeanValue { get; set; }
}
