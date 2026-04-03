using Microsoft.AspNetCore.Identity;

namespace MedicineOrganization.Api.Authorization;

public class ApplicationUser : IdentityUser<Guid>
{
    // This maps to the Account entity in your existing schema
    // The Id will match Account.Id
}
