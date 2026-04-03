using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class ObservationEndpoints
{
    public static void MapObservationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/observations")
            .RequireAuthorization();

        // Get all observations for the current patient's observation sessions
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            if (roleTypeClaim != "Patient" || string.IsNullOrEmpty(patientIdClaim))
            {
                return Results.Forbid();
            }

            var patientId = long.Parse(patientIdClaim);
            
            var observations = await db.Observations
                .Include(o => o.ObservationSession)
                .Include(o => o.SymptomMeasurement)
                .Where(o => o.ObservationSession.PatientId == patientId)
                .ToListAsync();
            
            return Results.Ok(observations);
        });

        // Get observation by ID - only accessible by the patient owner
        group.MapGet("/{id:guid}", async (Guid id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            if (roleTypeClaim != "Patient" || string.IsNullOrEmpty(patientIdClaim))
            {
                return Results.Forbid();
            }

            var patientId = long.Parse(patientIdClaim);
            
            var observation = await db.Observations
                .Include(o => o.ObservationSession)
                .Include(o => o.SymptomMeasurement)
                .FirstOrDefaultAsync(o => o.Id == id && o.ObservationSession.PatientId == patientId);
            
            if (observation == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(observation);
        });

        // Create observation - Patient only
        group.MapPost("/", async (CreateObservationDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            if (roleTypeClaim != "Patient" || string.IsNullOrEmpty(patientIdClaim))
            {
                return Results.Forbid();
            }

            var patientId = long.Parse(patientIdClaim);
            
            // Verify the observation session belongs to this patient
            var session = await db.ObservationSessions
                .FirstOrDefaultAsync(os => os.Id == dto.ObservationSessionId && os.PatientId == patientId);
            
            if (session == null)
            {
                return Results.Forbid();
            }

            var observation = new Observation
            {
                Id = Guid.NewGuid(),
                ObservationSessionId = dto.ObservationSessionId,
                ValueBoolean = dto.ValueBoolean,
                ValueNumeric = dto.ValueNumeric,
                ValueText = dto.ValueText,
                SymptomMeasurementId = dto.SymptomMeasurementId
            };

            db.Observations.Add(observation);
            await db.SaveChangesAsync();

            return Results.Created($"/api/observations/{observation.Id}", observation);
        })
        .RequireAuthorization("PatientOnly");

        // Update observation - Patient only
        group.MapPut("/{id:guid}", async (Guid id, UpdateObservationDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            if (roleTypeClaim != "Patient" || string.IsNullOrEmpty(patientIdClaim))
            {
                return Results.Forbid();
            }

            var patientId = long.Parse(patientIdClaim);
            
            var observation = await db.Observations
                .Include(o => o.ObservationSession)
                .FirstOrDefaultAsync(o => o.Id == id && o.ObservationSession.PatientId == patientId);
            
            if (observation == null)
            {
                return Results.NotFound();
            }

            if (dto.ValueBoolean.HasValue)
            {
                observation.ValueBoolean = dto.ValueBoolean.Value;
            }
            if (dto.ValueNumeric.HasValue)
            {
                observation.ValueNumeric = dto.ValueNumeric.Value;
            }
            if (dto.ValueText != null)
            {
                observation.ValueText = dto.ValueText;
            }
            if (dto.SymptomMeasurementId.HasValue)
            {
                observation.SymptomMeasurementId = dto.SymptomMeasurementId.Value;
            }

            await db.SaveChangesAsync();

            return Results.Ok(observation);
        })
        .RequireAuthorization("PatientOnly");

        // Delete observation - Patient only
        group.MapDelete("/{id:guid}", async (Guid id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            if (roleTypeClaim != "Patient" || string.IsNullOrEmpty(patientIdClaim))
            {
                return Results.Forbid();
            }

            var patientId = long.Parse(patientIdClaim);
            
            var observation = await db.Observations
                .Include(o => o.ObservationSession)
                .FirstOrDefaultAsync(o => o.Id == id && o.ObservationSession.PatientId == patientId);
            
            if (observation == null)
            {
                return Results.NotFound();
            }

            db.Observations.Remove(observation);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PatientOnly");
    }
}

public class CreateObservationDto
{
    public Guid ObservationSessionId { get; set; }
    public bool? ValueBoolean { get; set; }
    public double? ValueNumeric { get; set; }
    public string? ValueText { get; set; }
    public Guid SymptomMeasurementId { get; set; }
}

public class UpdateObservationDto
{
    public bool? ValueBoolean { get; set; }
    public double? ValueNumeric { get; set; }
    public string? ValueText { get; set; }
    public Guid? SymptomMeasurementId { get; set; }
}
