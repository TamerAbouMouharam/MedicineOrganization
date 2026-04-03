using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class PatientEndpoints
{
    public static void MapPatientEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/patients")
            .RequireAuthorization();

        // Get patient by ID - only accessible by the patient owner or their pharmacy
        group.MapGet("/{id:long}", async (long id, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            if (roleTypeClaim == "Patient" && !string.IsNullOrEmpty(patientIdClaim))
            {
                var currentPatientId = long.Parse(patientIdClaim);
                if (currentPatientId != id)
                {
                    return Results.Forbid();
                }
            }
            else if (roleTypeClaim == "Pharmacy" && !string.IsNullOrEmpty(pharmacyIdClaim))
            {
                // Pharmacies can view patient details for patients they have prescriptions for
                var hasPrescription = await db.Prescriptions
                    .AnyAsync(p => p.PatientId == id && p.PharmacyId == long.Parse(pharmacyIdClaim));
                
                if (!hasPrescription)
                {
                    return Results.Forbid();
                }
            }
            else
            {
                return Results.Forbid();
            }

            var patient = await db.Patients.FindAsync(id);
            if (patient == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(patient);
        });

        // Get current patient - only accessible by patient owner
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
            var patient = await db.Patients.FindAsync(patientId);
            if (patient == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(patient);
        });

        // Update patient - only accessible by patient owner
        group.MapPut("/", async (UpdatePatientDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            if (roleTypeClaim != "Patient" || string.IsNullOrEmpty(patientIdClaim))
            {
                return Results.Forbid();
            }

            var patientId = long.Parse(patientIdClaim);
            var patient = await db.Patients.FindAsync(patientId);
            if (patient == null)
            {
                return Results.NotFound();
            }

            patient.Name = dto.Name ?? patient.Name;
            patient.Email = dto.Email ?? patient.Email;
            patient.PhoneNumber = dto.PhoneNumber ?? patient.PhoneNumber;

            await db.SaveChangesAsync();

            return Results.Ok(patient);
        });
    }
}

public class UpdatePatientDto
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}
