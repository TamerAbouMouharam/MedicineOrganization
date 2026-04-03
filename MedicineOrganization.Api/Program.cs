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

// Add OpenAPI/Swagger support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

// Map endpoints
app.MapPrescriptionEndpoints();
app.MapPharmacyEndpoints();
app.MapPatientEndpoints();
app.MapMedicineEndpoints();
app.MapFactoryEndpoints();
app.MapChemicalEndpoints();
app.MapCompoundingEndpoints();
app.MapPharmacyMedicineEndpoints();
app.MapDoseScheduleEndpoints();
app.MapObservationSessionEndpoints();
app.MapObservationEndpoints();
app.MapSymptomMeasurementEndpoints();
app.MapSymptomDefinitionEndpoints();
app.MapMeasurementDefinitionEndpoints();

app.MapGet("/", () => "Hello World!");

app.Run();
