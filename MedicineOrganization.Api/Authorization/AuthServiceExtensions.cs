using System.Text;
using MedicineOrganization.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace MedicineOrganization.Api.Authorization;

public static class AuthServiceExtensions
{
    public static IServiceCollection AddCustomAuth(this IServiceCollection services, IConfiguration configuration)
    {
        // Add Identity with custom ApplicationUser
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
        {
            options.Password.RequiredLength = 6;
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
        })
        .AddEntityFrameworkStores<MedicalAppDbContext>()
        .AddDefaultTokenProviders()
        .AddClaimsPrincipalFactory<CustomUserClaimsPrincipalFactory>();

        // Configure JWT Authentication
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"] ?? "MedicalApp",
                ValidAudience = jwtSettings["Audience"] ?? "MedicalApp",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ClockSkew = TimeSpan.Zero
            };
        });

        // Add Authorization with custom policies
        services.AddAuthorization(options =>
        {
            options.AddPolicy("PharmacyOnly", policy => 
                policy.RequireClaim("role_type", "Pharmacy"));
            
            options.AddPolicy("PatientOnly", policy => 
                policy.RequireClaim("role_type", "Patient"));
            
            options.AddPolicy("Authenticated", policy => 
                policy.RequireAuthenticatedUser());
        });

        // Register custom authorization handler
        services.AddSingleton<IAuthorizationHandler, PrescriptionAuthorizationHandler>();
        
        // Required for accessing HttpContext in authorization handler
        services.AddHttpContextAccessor();

        return services;
    }
}
