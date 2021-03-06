using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace LIBRARY.Models
{
    [Table("Purchase")]
    public partial class Purchase
    {
        [Key]
        [Column("PurchaseID")]
        public int PurchaseId { get; set; }
        [Required]
        [DisplayName("Book Name")]
        [Column("BookID")]
        public int BookId { get; set; }
        [DisplayName("Book Name")]
        public string BookName { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Quantity { get; set; }
        [DisplayName("Supplier Name")]
        public string SupplierName { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Price { get; set; }
        [DataType(DataType.Date)]
        [DisplayName("Purchasing date")]
        public DateTime? PurchaseDate { get; set; }

        [ForeignKey(nameof(BookId))]
        [InverseProperty(nameof(BookInfo.Purchases))]
        public virtual BookInfo Book { get; set; }
    }
}
