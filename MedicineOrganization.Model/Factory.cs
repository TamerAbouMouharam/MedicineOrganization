using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("factory")]
    public class Factory
    {
        [Key][Column("id_")] public long Id { get; set; }
        [Column("name_")] public string Name { get; set; } = string.Empty;
        public ICollection<Medicine> Medicines { get; set; } = new List<Medicine>();
    }
}
