using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("dose_schedule")]
    public class DoseSchedule
    {
        [Key][Column("id_")] public long Id { get; set; }
        [ForeignKey(nameof(Prescription))][Column("prescription_id_")] public Guid PrescriptionId { get; set; }
        [Column("take_at_")] public DateTime TakeAt { get; set; }
        [Column("taken_")] public bool Taken { get; set; }
        [Column("taken_at_")] public DateTime? TakenAt { get; set; }
        [Column("patient_personal_note_")] public string PatientPersonalNote { get; set; } = string.Empty;
        [Column("created_at_")] public DateTime CreatedAt { get; set; }
        [Column("deleted_")] public bool Deleted { get; set; }

        public Prescription Prescription { get; set; } = null!;
        public ICollection<ObservationSession> ObservationSessions { get; set; } = new List<ObservationSession>();
    }
}
