using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("symptom_definition")]
    public class SymptomDefinition
    {
        [Key][Column("id_")] public Guid Id { get; set; }
        [Column("description_")] public string Description { get; set; } = string.Empty;
        [Column("name_")] public string Name { get; set; } = string.Empty;
        [Column("icon_")] public string Icon { get; set; } = string.Empty;
        public ICollection<SymptomMeasurement> SymptomMeasurements { get; set; } = new List<SymptomMeasurement>();
    }
}
