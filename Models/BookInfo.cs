using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace LIBRARY.Models
{
    [Table("BookInfo")]
    public partial class BookInfo
    {
        public BookInfo()
        {
            BookIssues = new HashSet<BookIssue>();
            BookReceives = new HashSet<BookReceive>();
            DamageInfos = new HashSet<DamageInfo>();
            Purchases = new HashSet<Purchase>();
        }

        [Key]
        [Column("BookID")]
        public int BookId { get; set; }
        [Required]
        [DisplayName("Book Name")]
        public string BookName { get; set; }
        [DisplayName("Author Name")]
        public string AuthorName { get; set; }
        [DisplayName("Co-Author Name")]
        public string CoAuthorName { get; set; }
        public int? Catagory { get; set; }
        public string Edition { get; set; }
        public string Publisher { get; set; }
        [DataType(DataType.Date)]
        [DisplayName("Publishing Date")]
        public DateTime? PublishDate { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Pages { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Volume { get; set; }
        [Column("ISBN_No")]
        [DisplayName("ISBN No")]
        public string IsbnNo { get; set; }
        [StringLength(50)]
        [DisplayName("Book-self-No")]
        public string BookSelfNo { get; set; }
        public string Location { get; set; }

        [ForeignKey(nameof(Catagory))]
        [InverseProperty(nameof(Category.BookInfos))]
        [DisplayName("Category")]
        public virtual Category CatagoryNavigation { get; set; }
        [InverseProperty(nameof(BookIssue.Book))]
        public virtual ICollection<BookIssue> BookIssues { get; set; }
        [InverseProperty(nameof(BookReceive.Book))]
        public virtual ICollection<BookReceive> BookReceives { get; set; }
        [InverseProperty(nameof(DamageInfo.Book))]
        public virtual ICollection<DamageInfo> DamageInfos { get; set; }
        [InverseProperty(nameof(Purchase.Book))]
        public virtual ICollection<Purchase> Purchases { get; set; }
    }
}
