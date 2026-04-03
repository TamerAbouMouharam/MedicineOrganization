using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("pharmacy_medicines")]
    public class PharmacyMedicine
    {
        [Key][Column("id_")] public long Id { get; set; }
        [ForeignKey(nameof(Pharmacy))][Column("pharmacy_id_")] public long PharmacyId { get; set; }
        [ForeignKey(nameof(Medicine))][Column("medicine_id_")] public long MedicineId { get; set; }
        [Column("quantity_")] public long Quantity { get; set; }
        public Pharmacy Pharmacy { get; set; } = null!;
        public Medicine Medicine { get; set; } = null!;
    }
}
