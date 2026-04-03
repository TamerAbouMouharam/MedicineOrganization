using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class DoseScheduleEndpoints
{
    public static void MapDoseScheduleEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/dose-schedules")
            .RequireAuthorization();

        // Get all dose schedules for prescriptions accessible to the user
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            IQueryable<DoseSchedule> query = db.DoseSchedules.Include(ds => ds.Prescription);

            if (roleTypeClaim == "Pharmacy" && !string.IsNullOrEmpty(pharmacyIdClaim))
            {
                var pharmacyId = long.Parse(pharmacyIdClaim);
                query = query.Where(ds => ds.Prescription.PharmacyId == pharmacyId);
            }
            else if (roleTypeClaim == "Patient" && !string.IsNullOrEmpty(patientIdClaim))
            {
                var patientId = long.Parse(patientIdClaim);
                query = query.Where(ds => ds.Prescription.PatientId == patientId);
            }
            else
            {
                return Results.Forbid();
            }

            var doseSchedules = await query.ToListAsync();
            return Results.Ok(doseSchedules);
        });

        // Get dose schedule by ID - only if user has access to the related prescription
        group.MapGet("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            var doseSchedule = await db.DoseSchedules
                .Include(ds => ds.Prescription)
                .FirstOrDefaultAsync(ds => ds.Id == id);
            
            if (doseSchedule == null)
            {
                return Results.NotFound();
            }

            bool hasAccess = roleTypeClaim switch
            {
                "Pharmacy" when !string.IsNullOrEmpty(pharmacyIdClaim) => 
                    doseSchedule.Prescription.PharmacyId == long.Parse(pharmacyIdClaim),
                "Patient" when !string.IsNullOrEmpty(patientIdClaim) => 
                    doseSchedule.Prescription.PatientId == long.Parse(patientIdClaim),
                _ => false
            };

            if (!hasAccess)
            {
                return Results.Forbid();
            }

            return Results.Ok(doseSchedule);
        });

        // Create dose schedule - Pharmacy only
        group.MapPost("/", async (CreateDoseScheduleDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;

            if (roleTypeClaim != "Pharmacy" || string.IsNullOrEmpty(pharmacyIdClaim))
            {
                return Results.Forbid();
            }

            var pharmacyId = long.Parse(pharmacyIdClaim);
            
            // Verify the prescription belongs to this pharmacy
            var prescription = await db.Prescriptions.FindAsync(dto.PrescriptionId);
            if (prescription == null || prescription.PharmacyId != pharmacyId)
            {
                return Results.Forbid();
            }

            var doseSchedule = new DoseSchedule
            {
                Id = dto.Id,
                PrescriptionId = dto.PrescriptionId,
                TakeAt = dto.TakeAt,
                Taken = dto.Taken,
                TakenAt = dto.TakenAt,
                PatientPersonalNote = dto.PatientPersonalNote ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                Deleted = false
            };

            db.DoseSchedules.Add(doseSchedule);
            await db.SaveChangesAsync();

            return Results.Created($"/api/dose-schedules/{doseSchedule.Id}", doseSchedule);
        })
        .RequireAuthorization("PharmacyOnly");

        // Update dose schedule - Pharmacy only or Patient (for marking as taken)
        group.MapPut("/{id:long}", async (long id, UpdateDoseScheduleDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            var doseSchedule = await db.DoseSchedules
                .Include(ds => ds.Prescription)
                .FirstOrDefaultAsync(ds => ds.Id == id);
            
            if (doseSchedule == null)
            {
                return Results.NotFound();
            }

            bool isPharmacyOwner = roleTypeClaim == "Pharmacy" && 
                                   !string.IsNullOrEmpty(pharmacyIdClaim) && 
                                   doseSchedule.Prescription.PharmacyId == long.Parse(pharmacyIdClaim);
            
            bool isPatientOwner = roleTypeClaim == "Patient" && 
                                  !string.IsNullOrEmpty(patientIdClaim) && 
                                  doseSchedule.Prescription.PatientId == long.Parse(patientIdClaim);

            if (!isPharmacyOwner && !isPatientOwner)
            {
                return Results.Forbid();
            }

            // Patients can only update Taken, TakenAt, and PersonalNote
            if (isPatientOwner)
            {
                if (dto.Taken.HasValue)
                {
                    doseSchedule.Taken = dto.Taken.Value;
                }
                if (dto.TakenAt.HasValue)
                {
                    doseSchedule.TakenAt = dto.TakenAt.Value;
                }
                if (dto.PatientPersonalNote != null)
                {
                    doseSchedule.PatientPersonalNote = dto.PatientPersonalNote;
                }
            }
            else // Pharmacy can update everything
            {
                if (dto.TakeAt.HasValue)
                {
                    doseSchedule.TakeAt = dto.TakeAt.Value;
                }
                if (dto.Taken.HasValue)
                {
                    doseSchedule.Taken = dto.Taken.Value;
                }
                if (dto.TakenAt.HasValue)
                {
                    doseSchedule.TakenAt = dto.TakenAt.Value;
                }
                if (dto.PatientPersonalNote != null)
                {
                    doseSchedule.PatientPersonalNote = dto.PatientPersonalNote;
                }
            }

            await db.SaveChangesAsync();

            return Results.Ok(doseSchedule);
        });

        // Delete dose schedule - Pharmacy only (soft delete)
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
            var doseSchedule = await db.DoseSchedules
                .Include(ds => ds.Prescription)
                .FirstOrDefaultAsync(ds => ds.Id == id);
            
            if (doseSchedule == null)
            {
                return Results.NotFound();
            }

            if (doseSchedule.Prescription.PharmacyId != pharmacyId)
            {
                return Results.Forbid();
            }

            doseSchedule.Deleted = true;
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PharmacyOnly");
    }
}

public class CreateDoseScheduleDto
{
    public long Id { get; set; }
    public Guid PrescriptionId { get; set; }
    public DateTime TakeAt { get; set; }
    public bool Taken { get; set; }
    public DateTime? TakenAt { get; set; }
    public string? PatientPersonalNote { get; set; }
}

public class UpdateDoseScheduleDto
{
    public DateTime? TakeAt { get; set; }
    public bool? Taken { get; set; }
    public DateTime? TakenAt { get; set; }
    public string? PatientPersonalNote { get; set; }
}
