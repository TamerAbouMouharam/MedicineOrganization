using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicineOrganization.Model
{
    [Table("chemical")]
    public class Chemical
    {
        [Key][Column("id_")] public long Id { get; set; }
        [Column("formal_name_")] public string FormalName { get; set; } = string.Empty;
        [Column("commercial_name_")] public string CommercialName { get; set; } = string.Empty;
        public ICollection<Compounding> Compoundings { get; set; } = new List<Compounding>();
    }
}
