using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class ObservationSessionEndpoints
{
    public static void MapObservationSessionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/observation-sessions")
            .RequireAuthorization();

        // Get all observation sessions for the current patient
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
            var sessions = await db.ObservationSessions
                .Include(os => os.DoseSchedule)
                    .ThenInclude(ds => ds.Prescription)
                .Where(os => os.PatientId == patientId)
                .ToListAsync();
            
            return Results.Ok(sessions);
        });

        // Get observation session by ID - only accessible by the patient owner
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
            var session = await db.ObservationSessions
                .Include(os => os.DoseSchedule)
                    .ThenInclude(ds => ds.Prescription)
                .FirstOrDefaultAsync(os => os.Id == id && os.PatientId == patientId);
            
            if (session == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(session);
        });

        // Create observation session - Patient only
        group.MapPost("/", async (CreateObservationSessionDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            if (roleTypeClaim != "Patient" || string.IsNullOrEmpty(patientIdClaim))
            {
                return Results.Forbid();
            }

            var patientId = long.Parse(patientIdClaim);
            
            // Verify the dose schedule belongs to this patient's prescription
            var doseSchedule = await db.DoseSchedules
                .Include(ds => ds.Prescription)
                .FirstOrDefaultAsync(ds => ds.Id == dto.DoseScheduleId);
            
            if (doseSchedule == null || doseSchedule.Prescription.PatientId != patientId)
            {
                return Results.Forbid();
            }

            var session = new ObservationSession
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                DoseScheduleId = dto.DoseScheduleId,
                CreatedAt = DateTime.UtcNow
            };

            db.ObservationSessions.Add(session);
            await db.SaveChangesAsync();

            return Results.Created($"/api/observation-sessions/{session.Id}", session);
        })
        .RequireAuthorization("PatientOnly");

        // Delete observation session - Patient only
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
            var session = await db.ObservationSessions
                .FirstOrDefaultAsync(os => os.Id == id && os.PatientId == patientId);
            
            if (session == null)
            {
                return Results.NotFound();
            }

            db.ObservationSessions.Remove(session);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PatientOnly");
    }
}

public class CreateObservationSessionDto
{
    public long DoseScheduleId { get; set; }
}
