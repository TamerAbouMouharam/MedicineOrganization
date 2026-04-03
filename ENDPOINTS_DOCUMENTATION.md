# CRUD Endpoints Implementation Guide

## Overview

This document describes all CRUD endpoints implemented for the Medicine Organization API with role-based authorization.

## Authorization Model

- **Pharmacy**: Can manage their own data (prescriptions, pharmacy medicines, dose schedules) and reference data (medicines, factories, chemicals, etc.)
- **Patient**: Can only access their own prescriptions, dose schedules, and observation data

## Endpoints by Entity

### 1. Pharmacy (`/api/pharmacies`)
**Access**: Pharmacy owners only (can only access their own pharmacy)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Get current pharmacy details |
| GET | `/{id}` | Get pharmacy by ID (must be owner) |
| PUT | `/` | Update current pharmacy details |

### 2. Patient (`/api/patients`)
**Access**: Patient owners only (can only access their own patient record)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Get current patient details |
| GET | `/{id}` | Get patient by ID (owner or related pharmacy) |
| PUT | `/` | Update current patient details |

### 3. Medicine (`/api/medicines`)
**Access**: READ (both roles), WRITE (pharmacy only)

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/` | Get all medicines | Both |
| GET | `/{id}` | Get medicine by ID | Both |
| POST | `/` | Create medicine | Pharmacy |
| PUT | `/{id}` | Update medicine | Pharmacy |
| DELETE | `/{id}` | Delete medicine | Pharmacy |

### 4. Factory (`/api/factories`)
**Access**: READ (both roles), WRITE (pharmacy only)

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/` | Get all factories | Both |
| GET | `/{id}` | Get factory by ID | Both |
| POST | `/` | Create factory | Pharmacy |
| PUT | `/{id}` | Update factory | Pharmacy |
| DELETE | `/{id}` | Delete factory | Pharmacy |

### 5. Chemical (`/api/chemicals`)
**Access**: READ (both roles), WRITE (pharmacy only)

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/` | Get all chemicals | Both |
| GET | `/{id}` | Get chemical by ID | Both |
| POST | `/` | Create chemical | Pharmacy |
| PUT | `/{id}` | Update chemical | Pharmacy |
| DELETE | `/{id}` | Delete chemical | Pharmacy |

### 6. Compounding (`/api/compoundings`)
**Access**: READ (both roles), WRITE (pharmacy only)

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/` | Get all compoundings | Both |
| GET | `/{id}` | Get compounding by ID | Both |
| POST | `/` | Create compounding | Pharmacy |
| PUT | `/{id}` | Update compounding | Pharmacy |
| DELETE | `/{id}` | Delete compounding | Pharmacy |

### 7. Pharmacy Medicine (`/api/pharmacy-medicines`)
**Access**: Pharmacy only (manages their own inventory)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Get all medicines for current pharmacy |
| GET | `/{id}` | Get specific pharmacy medicine (must belong to pharmacy) |
| POST | `/` | Add medicine to pharmacy inventory |
| PUT | `/{id}` | Update medicine quantity |
| DELETE | `/{id}` | Remove medicine from inventory |

### 8. Prescription (`/api/prescriptions`)
**Access**: 
- Patients: Can only access their own prescriptions
- Pharmacies: Can only access prescriptions they issued

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/` | Get prescriptions for current user | Both |
| GET | `/{id}` | Get prescription by ID | Both (with ownership check) |
| POST | `/` | Create prescription | Pharmacy |
| DELETE | `/{id}` | Soft delete prescription | Pharmacy |

### 9. Dose Schedule (`/api/dose-schedules`)
**Access**: Based on prescription ownership

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/` | Get dose schedules for accessible prescriptions | Both |
| GET | `/{id}` | Get dose schedule by ID | Both (with ownership check) |
| POST | `/` | Create dose schedule | Pharmacy |
| PUT | `/{id}` | Update dose schedule | Both (patients can only mark as taken) |
| DELETE | `/{id}` | Soft delete dose schedule | Pharmacy |

### 10. Observation Session (`/api/observation-sessions`)
**Access**: Patient only

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Get all observation sessions for current patient |
| GET | `/{id}` | Get observation session by ID |
| POST | `/` | Create observation session |
| DELETE | `/{id}` | Delete observation session |

### 11. Observation (`/api/observations`)
**Access**: Patient only

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/` | Get all observations for current patient |
| GET | `/{id}` | Get observation by ID |
| POST | `/` | Create observation |
| PUT | `/{id}` | Update observation |
| DELETE | `/{id}` | Delete observation |

### 12. Symptom Measurement (`/api/symptom-measurements`)
**Access**: READ (both roles), WRITE (pharmacy only)

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/` | Get all symptom measurements | Both |
| GET | `/{id}` | Get symptom measurement by ID | Both |
| POST | `/` | Create symptom measurement | Pharmacy |
| PUT | `/{id}` | Update symptom measurement | Pharmacy |
| DELETE | `/{id}` | Delete symptom measurement | Pharmacy |

### 13. Symptom Definition (`/api/symptom-definitions`)
**Access**: READ (both roles), WRITE (pharmacy only)

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/` | Get all symptom definitions | Both |
| GET | `/{id}` | Get symptom definition by ID | Both |
| POST | `/` | Create symptom definition | Pharmacy |
| PUT | `/{id}` | Update symptom definition | Pharmacy |
| DELETE | `/{id}` | Delete symptom definition | Pharmacy |

### 14. Measurement Definition (`/api/measurement-definitions`)
**Access**: READ (both roles), WRITE (pharmacy only)

| Method | Endpoint | Description | Role |
|--------|----------|-------------|------|
| GET | `/` | Get all measurement definitions | Both |
| GET | `/{id}` | Get measurement definition by ID | Both |
| POST | `/` | Create measurement definition | Pharmacy |
| PUT | `/{id}` | Update measurement definition | Pharmacy |
| DELETE | `/{id}` | Delete measurement definition | Pharmacy |

## Authentication Flow

1. **Register** as pharmacy or patient:
   - `POST /api/auth/register-pharmacy`
   - `POST /api/auth/register-patient`

2. **Login** to get JWT token:
   - `POST /api/auth/login`

3. **Use token** in Authorization header:
   ```
   Authorization: Bearer <your-token>
   ```

## Key Security Features

1. **Role-based access control**: Different permissions for Pharmacy vs Patient roles
2. **Resource ownership**: Users can only access resources related to them
3. **Claim-based authorization**: JWT tokens contain role_type, pharmacy_id, and patient_id claims
4. **Soft deletes**: Prescriptions and dose schedules use soft delete (Deleted flag)
5. **Relationship validation**: Cross-entity relationships are validated before operations

## Example Usage

### Patient accessing their prescriptions:
```bash
# Login as patient
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"patient1","password":"password123"}'

# Get prescriptions (only patient's own prescriptions)
curl -X GET http://localhost:5000/api/prescriptions \
  -H "Authorization: Bearer <token>"
```

### Pharmacy creating a prescription:
```bash
# Login as pharmacy
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"pharmacy1","password":"password123"}'

# Create prescription
curl -X POST http://localhost:5000/api/prescriptions \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "patientId": 1,
    "medicineId": 1,
    "dose": "500mg",
    "frequency": "twice daily",
    "startDate": "2024-01-01",
    "endDate": "2024-01-15",
    "foodRequirement": "with food"
  }'
```
