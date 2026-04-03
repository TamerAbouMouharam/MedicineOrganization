namespace MedicineOrganization.Api.Authorization;

public class UserContext
{
    public Guid AccountId { get; set; }
    public bool IsPharmacy { get; set; }
    public bool IsPatient { get; set; }
    public long? PharmacyId { get; set; }
    public long? PatientId { get; set; }
}
