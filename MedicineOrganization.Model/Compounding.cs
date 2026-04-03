using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("compaounding")] // Preserving diagram typo
    public class Compounding
    {
        [Key][Column("id_")] public long Id { get; set; }
        [ForeignKey(nameof(Medicine))][Column("medicine_id_")] public long MedicineId { get; set; }
        [ForeignKey(nameof(Chemical))][Column("chemical_id_")] public long ChemicalId { get; set; }
        [Column("quantity_")] public double Quantity { get; set; }
        public Medicine Medicine { get; set; } = null!;
        public Chemical Chemical { get; set; } = null!;
    }
}
