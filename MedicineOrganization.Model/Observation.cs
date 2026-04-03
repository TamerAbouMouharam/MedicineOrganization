using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("observation")]
    public class Observation
    {
        [Key][Column("id_")] public Guid Id { get; set; }
        [ForeignKey(nameof(ObservationSession))][Column("observation_session_id_")] public Guid ObservationSessionId { get; set; }
        [Column("value_boolean_")] public bool? ValueBoolean { get; set; }
        [Column("value_numeric_")] public double? ValueNumeric { get; set; }
        [Column("value_text_")] public string? ValueText { get; set; }
        [ForeignKey(nameof(SymptomMeasurement))][Column("symptom_measurement_id_")] public Guid SymptomMeasurementId { get; set; }

        public ObservationSession ObservationSession { get; set; } = null!;
        public SymptomMeasurement SymptomMeasurement { get; set; } = null!;
    }
}
