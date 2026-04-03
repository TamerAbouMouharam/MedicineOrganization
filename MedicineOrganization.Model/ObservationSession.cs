using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("observation_session")]
    public class ObservationSession
    {
        [Key][Column("id_")] public Guid Id { get; set; }
        [ForeignKey(nameof(Patient))][Column("patient_id_")] public long PatientId { get; set; }
        [ForeignKey(nameof(DoseSchedule))][Column("dose_schedule_id_")] public long DoseScheduleId { get; set; }
        [Column("created_at_")] public DateTime CreatedAt { get; set; }

        public Patient Patient { get; set; } = null!;
        public DoseSchedule DoseSchedule { get; set; } = null!;
        public ICollection<Observation> Observations { get; set; } = new List<Observation>();
    }
}
