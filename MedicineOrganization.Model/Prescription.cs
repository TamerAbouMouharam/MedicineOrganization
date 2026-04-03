using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("prescription")]
    public class Prescription
    {
        [Key][Column("id_")] public Guid Id { get; set; }
        [ForeignKey(nameof(Patient))][Column("patient_id_")] public long PatientId { get; set; }
        [ForeignKey(nameof(Medicine))][Column("medicine_id_")] public long MedicineId { get; set; }
        [Column("dose_")] public string Dose { get; set; } = string.Empty;
        [Column("frequency_")] public string Frequency { get; set; } = string.Empty;
        [Column("start_date_")] public DateOnly StartDate { get; set; }
        [Column("end_date_")] public DateOnly EndDate { get; set; }
        [Column("issued_at_")] public DateTime IssuedAt { get; set; }
        [Column("by_pharmacist_")] public bool ByPharmacist { get; set; }
        [ForeignKey(nameof(Pharmacy))][Column("pharmacy_id_")] public long PharmacyId { get; set; }
        [Column("food_requirement_")] public string FoodRequirement { get; set; } = string.Empty;
        [Column("deleted_")] public bool Deleted { get; set; }

        public Patient Patient { get; set; } = null!;
        public Medicine Medicine { get; set; } = null!;
        public Pharmacy Pharmacy { get; set; } = null!;
        public ICollection<DoseSchedule> DoseSchedules { get; set; } = new List<DoseSchedule>();
    }
}
