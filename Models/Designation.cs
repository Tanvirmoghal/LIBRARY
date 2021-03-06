using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace LIBRARY.Models
{
    [Table("Designation")]
    public partial class Designation
    {
        public Designation()
        {
            OfficerInfos = new HashSet<OfficerInfo>();
        }

        [Key]
        [Column("DesignationID")]
        public int DesignationId { get; set; }
        [Required]
        [DisplayName("Designation Name")]
        public string DesignationName { get; set; }

        [InverseProperty(nameof(OfficerInfo.Designation))]
        public virtual ICollection<OfficerInfo> OfficerInfos { get; set; }
    }
}
