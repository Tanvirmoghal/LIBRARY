using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace LIBRARY.Models
{
    [Table("OfficerInfo")]
    public partial class OfficerInfo
    {
        public OfficerInfo()
        {
            BookIssues = new HashSet<BookIssue>();
            BookReceives = new HashSet<BookReceive>();
        }

        [Key]
        [Column("OfficerID")]
        public int OfficerId { get; set; }
        [Required]
        [DisplayName("Officer Name")]
        public string OfficerName { get; set; }
        [Column("DesignationID")]
        [Required]
        [DisplayName("Designation")]
        public int DesignationId { get; set; }
        [Column("SectionID")]
        [Required]
        [DisplayName("Section")]
        public int SectionId { get; set; }
        [Column("OfficerNID")]
        [StringLength(17)]
        [DisplayName("officer NID")]
        public string OfficerNid { get; set; }
        [StringLength(11)]
        [DisplayName("Phone No.")]
        public string PhoneNo { get; set; }

        [ForeignKey(nameof(DesignationId))]
        [InverseProperty("OfficerInfos")]
        
        public virtual Designation Designation { get; set; }
        [ForeignKey(nameof(SectionId))]
        [InverseProperty("OfficerInfos")]
        public virtual Section Section { get; set; }
        [InverseProperty(nameof(BookIssue.Officer))]
        public virtual ICollection<BookIssue> BookIssues { get; set; }
        [InverseProperty(nameof(BookReceive.Officer))]
        public virtual ICollection<BookReceive> BookReceives { get; set; }
    }
}
