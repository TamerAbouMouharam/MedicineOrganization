using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("measurement_definition")]
    public class MeasurementDefinition
    {
        [Key][Column("id_")] public Guid Id { get; set; }
        [Column("name_")] public string Name { get; set; } = string.Empty;
        [Column("unit_")] public string Unit { get; set; } = string.Empty;
        public ICollection<SymptomMeasurement> SymptomMeasurements { get; set; } = new List<SymptomMeasurement>();
    }
}
