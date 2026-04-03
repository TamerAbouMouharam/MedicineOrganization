using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("patient")]
    public class Patient
    {
        [Key][Column("id_")] public long Id { get; set; }
        [Column("name_")] public string Name { get; set; } = string.Empty;
        [Column("email_")] public string Email { get; set; } = string.Empty;
        [Column("phone_number_")] public string PhoneNumber { get; set; } = string.Empty;

        [ForeignKey(nameof(Account))][Column("account_id_")] public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<ObservationSession> ObservationSessions { get; set; } = new List<ObservationSession>();
    }
}
