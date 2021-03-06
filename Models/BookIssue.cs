using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace LIBRARY.Models
{
    [Table("BookIssue")]
    public partial class BookIssue
    {
        public BookIssue()
        {
            BookReceives = new HashSet<BookReceive>();
        }

        [Key]
        [Column("IssueID")]
        public int IssueId { get; set; }
        [Column("BookID")]
        [Required]
        [DisplayName("Book Name")]
        public int? BookId { get; set; }
        [DataType(DataType.Date)]
        [Required]
        [DisplayName("Issue Date")]
        public DateTime? IssueDate { get; set; }
        [Column("OfficerID")]
        [Required]
        [DisplayName("Officer Name")]
        public int? OfficerId { get; set; }
        [DataType(DataType.Date)]
        [Required]
        [DisplayName("Return Date")]
        public DateTime? ReturnDate { get; set; }

        [ForeignKey(nameof(BookId))]
        [InverseProperty(nameof(BookInfo.BookIssues))]
        public virtual BookInfo Book { get; set; }
        [ForeignKey(nameof(OfficerId))]
        [InverseProperty(nameof(OfficerInfo.BookIssues))]
        public virtual OfficerInfo Officer { get; set; }
        [InverseProperty(nameof(BookReceive.Issue))]
        public virtual ICollection<BookReceive> BookReceives { get; set; }
    }
}
