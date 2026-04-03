using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("symptom_measurement")]
    public class SymptomMeasurement
    {
        [Key][Column("id_")] public Guid Id { get; set; }
        [ForeignKey(nameof(SymptomDefinition))][Column("symptom_id_")] public Guid SymptomId { get; set; }
        [ForeignKey(nameof(MeasurementDefinition))][Column("measurement_id_")] public Guid MeasurementId { get; set; }
        [Column("max_value_")] public string MaxValue { get; set; } = string.Empty;
        [Column("min_value_")] public string MinValue { get; set; } = string.Empty;
        [Column("mean_value_")] public string MeanValue { get; set; } = string.Empty;

        public SymptomDefinition SymptomDefinition { get; set; } = null!;
        public MeasurementDefinition MeasurementDefinition { get; set; } = null!;
        public ICollection<Observation> Observations { get; set; } = new List<Observation>();
    }
}
