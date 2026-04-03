using System.Security.Claims;
using MedicineOrganization.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Authorization;

public class PrescriptionAuthorizationRequirement : IAuthorizationRequirement
{
    // Marker interface - no additional properties needed
}

public class PrescriptionAuthorizationHandler : AuthorizationHandler<PrescriptionAuthorizationRequirement>
{
    private readonly MedicalAppDbContext _dbContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PrescriptionAuthorizationHandler(
        MedicalAppDbContext dbContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _dbContext = dbContext;
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PrescriptionAuthorizationRequirement requirement)
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null || !user.Identity?.IsAuthenticated ?? true)
        {
            return;
        }

        // Get the prescription ID from resource (passed via authorization context)
        var prescriptionId = context.Resource as Guid?;
        if (!prescriptionId.HasValue)
        {
            // Try to get from route or query
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.Request.RouteValues.TryGetValue("id", out var idObj) == true)
            {
                if (Guid.TryParse(idObj?.ToString(), out var parsedId))
                {
                    prescriptionId = parsedId;
                }
            }
        }

        if (!prescriptionId.HasValue)
        {
            return;
        }

        // Get user claims
        var accountIdClaim = user.FindFirst("account_id")?.Value;
        var roleTypeClaim = user.FindFirst("role_type")?.Value;
        var pharmacyIdClaim = user.FindFirst("pharmacy_id")?.Value;
        var patientIdClaim = user.FindFirst("patient_id")?.Value;

        if (string.IsNullOrEmpty(accountIdClaim))
        {
            return;
        }

        var accountId = Guid.Parse(accountIdClaim);

        // Fetch the prescription from database
        var prescription = await _dbContext.Prescriptions
            .FirstOrDefaultAsync(p => p.Id == prescriptionId.Value);

        if (prescription == null)
        {
            return;
        }

        // Authorization logic
        bool isAuthorized = false;

        if (roleTypeClaim == "Pharmacy" && !string.IsNullOrEmpty(pharmacyIdClaim))
        {
            var pharmacyId = long.Parse(pharmacyIdClaim);
            // Pharmacy can access prescriptions related to it
            isAuthorized = prescription.PharmacyId == pharmacyId;
        }
        else if (roleTypeClaim == "Patient" && !string.IsNullOrEmpty(patientIdClaim))
        {
            var patientId = long.Parse(patientIdClaim);
            // Patient can only access prescriptions related to them
            isAuthorized = prescription.PatientId == patientId;
        }

        if (isAuthorized)
        {
            context.Succeed(requirement);
        }
    }
}
