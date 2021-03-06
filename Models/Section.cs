using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace LIBRARY.Models
{
    [Table("Section")]
    public partial class Section
    {
        public Section()
        {
            OfficerInfos = new HashSet<OfficerInfo>();
        }

        [Key]
        [Column("SectionID")]
        public int SectionId { get; set; }
        [Required]
        [DisplayName("Section Name")]
        public string SectionName { get; set; }

        [InverseProperty(nameof(OfficerInfo.Section))]
        public virtual ICollection<OfficerInfo> OfficerInfos { get; set; }
    }
}
