using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("pharmacy")]
    public class Pharmacy
    {
        [Key][Column("id_")] public long Id { get; set; }
        [Column("name_")] public string Name { get; set; } = string.Empty;
        [Column("location_")] public Point? Location { get; set; } // PostGIS
        [Column("pharmacist_name_")] public string PharmacistName { get; set; } = string.Empty;

        [ForeignKey(nameof(Account))][Column("account_id_")] public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<PharmacyMedicine> PharmacyMedicines { get; set; } = new List<PharmacyMedicine>();
    }
}
