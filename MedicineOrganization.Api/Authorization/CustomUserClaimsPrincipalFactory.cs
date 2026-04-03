using System.Security.Claims;
using MedicineOrganization.Data;
using MedicineOrganization.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MedicineOrganization.Api.Authorization;

public class CustomUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser>
{
    private readonly MedicalAppDbContext _dbContext;

    public CustomUserClaimsPrincipalFactory(
        UserManager<ApplicationUser> userManager,
        MedicalAppDbContext dbContext)
        : base(userManager)
    {
        _dbContext = dbContext;
    }

    public override async Task<ClaimsPrincipal> CreateAsync(ApplicationUser user)
    {
        var principal = await base.CreateAsync(user);
        var identity = (ClaimsIdentity)principal.Identity!;

        // Get account from database
        var account = await _dbContext.Accounts.FindAsync(user.Id);
        if (account != null)
        {
            identity.AddClaim(new Claim("account_id", user.Id.ToString()));

            // Check if this account is linked to a Pharmacy
            var pharmacy = await _dbContext.Pharmacies
                .FirstOrDefaultAsync(p => p.AccountId == user.Id);
            
            if (pharmacy != null)
            {
                identity.AddClaim(new Claim("role_type", "Pharmacy"));
                identity.AddClaim(new Claim("pharmacy_id", pharmacy.Id.ToString()));
            }

            // Check if this account is linked to a Patient
            var patient = await _dbContext.Patients
                .FirstOrDefaultAsync(p => p.AccountId == user.Id);
            
            if (patient != null)
            {
                identity.AddClaim(new Claim("role_type", "Patient"));
                identity.AddClaim(new Claim("patient_id", patient.Id.ToString()));
            }
        }

        return principal;
    }
}
