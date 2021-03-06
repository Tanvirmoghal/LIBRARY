using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace LIBRARY.Models
{
    [Table("DamageInfo")]
    public partial class DamageInfo
    {
        [Key]
        [Column("DamageID")]
        public int DamageId { get; set; }
        [Column("BookID")]
        [Required]
        [DisplayName("Book Name")]
        public int? BookId { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        [Required]
        [DisplayName("Damaged Quantity")]
        public decimal? DamageQuantity { get; set; }
        [DataType(DataType.Date)]
        [Required]
        [DisplayName("Damaging Date")]
        public DateTime? DamageDate { get; set; }
        public string Remarks { get; set; }

        [ForeignKey(nameof(BookId))]
        [InverseProperty(nameof(BookInfo.DamageInfos))]
        public virtual BookInfo Book { get; set; }
    }
}
