using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("medicine")]
    public class Medicine
    {
        [Key][Column("id_")] public long Id { get; set; }
        [Column("name_")] public string Name { get; set; } = string.Empty;
        [Column("buy_price_")] public decimal BuyPrice { get; set; }
        [Column("sell_price_")] public decimal SellPrice { get; set; }
        [Column("pharmaceutical_form_")] public string PharmaceuticalForm { get; set; } = string.Empty;
        [Column("box_")] public long Box { get; set; }
        [Column("capacity_")] public double Capacity { get; set; }
        [Column("capacity_metric_")] public string CapacityMetric { get; set; } = string.Empty;

        [ForeignKey(nameof(Factory))][Column("factory_id_")] public long FactoryId { get; set; }
        public Factory Factory { get; set; } = null!;

        public ICollection<Compounding> Compoundings { get; set; } = new List<Compounding>();
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<PharmacyMedicine> PharmacyMedicines { get; set; } = new List<PharmacyMedicine>();
    }
}
