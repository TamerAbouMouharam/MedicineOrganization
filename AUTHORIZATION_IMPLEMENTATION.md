# ASP.NET Core Identity Authorization Implementation

This document explains how to handle role-based authorization for Pharmacy and Patient accounts using ASP.NET Core Identity Framework in a Minimal API setup.

## Overview

The implementation provides:
- **Two user types**: Pharmacy and Patient
- **Role-based access control**: Patients can only access their own prescriptions, Pharmacies can only access prescriptions they issued
- **JWT Authentication**: Secure token-based authentication
- **Custom authorization handlers**: Fine-grained access control at the resource level

## Architecture

### 1. Database Schema (Existing)

Your existing schema already supports the two-role structure:

```
Account (id_, username_, password_)
    ├── Pharmacy (account_id_ → Account.id_)
    └── Patient (account_id_ → Account.id_)

Prescription (patient_id_, pharmacy_id_, ...)
```

### 2. New Components Created

#### ApplicationUser (`Authorization/ApplicationUser.cs`)
Extends ASP.NET Core Identity's `IdentityUser<Guid>` to integrate with your existing `Account` entity. The `Id` matches `Account.Id`.

#### CustomUserClaimsPrincipalFactory (`Authorization/CustomUserClaimsPrincipalFactory.cs`)
Enriches the JWT token with custom claims:
- `account_id`: Links to the Account entity
- `role_type`: "Pharmacy" or "Patient"
- `pharmacy_id`: The pharmacy's ID (if applicable)
- `patient_id`: The patient's ID (if applicable)

#### PrescriptionAuthorizationHandler (`Authorization/PrescriptionAuthorizationHandler.cs`)
Implements resource-based authorization to ensure:
- Patients can only access prescriptions where `Prescription.PatientId == their PatientId`
- Pharmacies can only access prescriptions where `Prescription.PharmacyId == their PharmacyId`

#### AuthServiceExtensions (`Authorization/AuthServiceExtensions.cs`)
Configures:
- ASP.NET Core Identity with Entity Framework
- JWT Bearer authentication
- Authorization policies ("PharmacyOnly", "PatientOnly")
- Custom authorization handlers

#### AuthController (`Authorization/AuthController.cs`)
Provides endpoints for:
- `POST /api/auth/register-pharmacy` - Register a new pharmacy account
- `POST /api/auth/register-patient` - Register a new patient account
- `POST /api/auth/login` - Authenticate and get JWT token

#### PrescriptionEndpoints (`Endpoints/PrescriptionEndpoints.cs`)
Minimal API endpoints for prescription management with proper authorization:
- `GET /api/prescriptions/{id}` - Get single prescription (resource-based auth)
- `GET /api/prescriptions` - Get all prescriptions for current user
- `POST /api/prescriptions` - Create prescription (Pharmacy only)
- `DELETE /api/prescriptions/{id}` - Delete prescription (Pharmacy only)

## Setup Instructions

### 1. Update Program.cs

```csharp
using MedicineOrganization.Api.Authorization;
using MedicineOrganization.Api.Endpoints;
using MedicineOrganization.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MedicalAppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions => npgsqlOptions.UseNetTopologySuite()));

// Add custom authentication and authorization
builder.Services.AddCustomAuth(builder.Configuration);

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

// Map endpoints
app.MapPrescriptionEndpoints();

app.Run();
```

### 2. Add Required NuGet Packages

In `MedicineOrganization.Api.csproj`:
```xml
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="10.0.0" />
<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="10.0.0" />
<PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.0" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="7.2.0" />
```

### 3. Configure appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=medical_app;Username=postgres;Password=postgres"
  },
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "MedicalApp",
    "Audience": "MedicalApp"
  }
}
```

### 4. Update Database Context

Make sure `MedicalAppDbContext` is configured for Identity. You may need to add Identity tables or map them to your existing `Account` table.

## Usage Examples

### Register a Pharmacy

```bash
curl -X POST https://localhost:5001/api/auth/register-pharmacy \
  -H "Content-Type: application/json" \
  -d '{
    "username": "pharmacy1",
    "email": "pharmacy1@example.com",
    "password": "password123"
  }'
```

### Register a Patient

```bash
curl -X POST https://localhost:5001/api/auth/register-patient \
  -H "Content-Type: application/json" \
  -d '{
    "username": "patient1",
    "email": "patient1@example.com",
    "password": "password123"
  }'
```

### Login

```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "pharmacy1",
    "password": "password123"
  }'
```

Response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "userId": "guid-here"
}
```

### Access Prescriptions (with JWT token)

```bash
curl -X GET https://localhost:5001/api/prescriptions \
  -H "Authorization: Bearer YOUR_JWT_TOKEN_HERE"
```

## Authorization Flow

1. **User Registration**: When a pharmacy or patient registers, they get an `ApplicationUser` record in the Identity system
2. **Link to Existing Entities**: After registration, link the user to your existing `Pharmacy` or `Patient` table by setting the `AccountId`
3. **Login**: User authenticates and receives a JWT token containing their role claims
4. **API Access**: 
   - For list operations: Filter based on role claims
   - For single resource access: Use resource-based authorization handler

## Key Security Features

1. **Claim-based authentication**: Role information is embedded in JWT tokens
2. **Resource-based authorization**: Each prescription access is validated against the user's role and associated IDs
3. **Policy-based access**: Separate policies for Pharmacy-only and Patient-only operations
4. **Soft delete support**: Respects existing soft-delete filters on prescriptions

## Migration Considerations

If you want to use your existing `Account` table for Identity:

1. Add Identity columns to the `Account` table (or create a migration)
2. Or configure Identity to use your existing `Account` table by customizing the `MedicalAppDbContext`

Example of mapping Identity to existing Account table:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);
    
    // Map Identity tables to your existing schema
    modelBuilder.Entity<ApplicationUser>()
        .ToTable("account");
    
    // Continue with your existing configuration...
}
```

## Testing Authorization

1. Register a patient account
2. Login as the patient and get a token
3. Try to access another patient's prescription → Should return 403 Forbidden
4. Register a pharmacy account
5. Login as the pharmacy and get a token
6. Create a prescription
7. Try to access it as the patient → Should work if patient matches
8. Try to access it as a different pharmacy → Should return 403 Forbidden
