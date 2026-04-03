using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("account")]
    public class Account
    {
        [Key][Column("id_")] public Guid Id { get; set; }
        [Column("username_")] public string Username { get; set; } = string.Empty;
        [Column("password_")] public string Password { get; set; } = string.Empty;

        public Pharmacy? Pharmacy { get; set; }
        public Patient? Patient { get; set; }
    }
}
