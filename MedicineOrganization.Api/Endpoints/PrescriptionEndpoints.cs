using System.Security.Claims;
using MedicineOrganization.Api.Authorization;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Endpoints;

public static class PrescriptionEndpoints
{
    public static void MapPrescriptionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/prescriptions")
            .RequireAuthorization();

        // Get prescription by ID - uses custom authorization handler
        group.MapGet("/{id:guid}", async (Guid id, MedicalAppDbContext db, IAuthorizationService auth, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            
            // Use the authorization service with our custom requirement
            var authorizationResult = await auth.AuthorizeAsync(user, id, new PrescriptionAuthorizationRequirement());
            
            if (!authorizationResult.Succeeded)
            {
                return Results.Forbid();
            }

            var prescription = await db.Prescriptions.FindAsync(id);
            if (prescription == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(prescription);
        });

        // Get all prescriptions for the current user
        group.MapGet("/", async (MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            
            var accountIdClaim = user.FindFirst("account_id")?.Value;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;
            var patientIdClaim = user.FindFirst("patient_id")?.Value;

            if (string.IsNullOrEmpty(accountIdClaim))
            {
                return Results.Unauthorized();
            }

            IQueryable<Prescription> query = db.Prescriptions;

            if (roleTypeClaim == "Pharmacy" && !string.IsNullOrEmpty(pharmacyIdClaim))
            {
                var pharmacyId = long.Parse(pharmacyIdClaim);
                query = query.Where(p => p.PharmacyId == pharmacyId);
            }
            else if (roleTypeClaim == "Patient" && !string.IsNullOrEmpty(patientIdClaim))
            {
                var patientId = long.Parse(patientIdClaim);
                query = query.Where(p => p.PatientId == patientId);
            }
            else
            {
                return Results.Forbid();
            }

            var prescriptions = await query.ToListAsync();
            return Results.Ok(prescriptions);
        });

        // Create prescription - Pharmacy only
        group.MapPost("/", async (CreatePrescriptionDto dto, MedicalAppDbContext db, HttpContext httpContext) =>
        {
            var user = httpContext.User;
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;

            if (roleTypeClaim != "Pharmacy" || string.IsNullOrEmpty(pharmacyIdClaim))
            {
                return Results.Forbid();
            }

            var pharmacyId = long.Parse(pharmacyIdClaim);

            var prescription = new Prescription
            {
                Id = Guid.NewGuid(),
                PatientId = dto.PatientId,
                MedicineId = dto.MedicineId,
                Dose = dto.Dose,
                Frequency = dto.Frequency,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IssuedAt = DateTime.UtcNow,
                ByPharmacist = true,
                PharmacyId = pharmacyId,
                FoodRequirement = dto.FoodRequirement ?? string.Empty,
                Deleted = false
            };

            db.Prescriptions.Add(prescription);
            await db.SaveChangesAsync();

            return Results.Created($"/api/prescriptions/{prescription.Id}", prescription);
        })
        .RequireAuthorization("PharmacyOnly");

        // Delete prescription - Pharmacy only
        group.MapDelete("/{id:guid}", async (Guid id, MedicalAppDbContext db, HttpContext httpContext, IAuthorizationService auth) =>
        {
            var user = httpContext.User;
            
            // First check if user is authorized to access this prescription
            var authorizationResult = await auth.AuthorizeAsync(user, id, new PrescriptionAuthorizationRequirement());
            if (!authorizationResult.Succeeded)
            {
                return Results.Forbid();
            }

            // Then check if user is a pharmacy (only pharmacies can delete)
            var roleTypeClaim = user.FindFirst("role_type")?.Value;
            if (roleTypeClaim != "Pharmacy")
            {
                return Results.Forbid();
            }

            var prescription = await db.Prescriptions.FindAsync(id);
            if (prescription == null)
            {
                return Results.NotFound();
            }

            prescription.Deleted = true;
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization("PharmacyOnly");
    }
}

public class CreatePrescriptionDto
{
    public long PatientId { get; set; }
    public long MedicineId { get; set; }
    public string Dose { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string? FoodRequirement { get; set; }
}
