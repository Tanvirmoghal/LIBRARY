using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace LIBRARY.Models
{
    [Table("BookReceive")]
    public partial class BookReceive
    {
        [Key]
        [Column("ReceiveID")]
        public int ReceiveId { get; set; }
        [Column("IssueID")]
        [DisplayName("Issue ID")]
        public int? IssueId { get; set; }
        [Column("BookID")]
        public int? BookId { get; set; }
        [Column("OfficerID")]
        public int? OfficerId { get; set; }
        [DisplayName("Receiver's Name")]
        public string ReceiverName { get; set; }
        [DisplayName("Reciever's Designation")]

        public string ReceiverDesignation { get; set; }
        [StringLength(50)]
        [DisplayName("Phone No.")]
        public string PhoneNo { get; set; }
        [DataType(DataType.Date)]
        [Required]
        [DisplayName("Receiving Date")]
        public DateTime? ReceiveDate { get; set; }

        [ForeignKey(nameof(BookId))]
        [InverseProperty(nameof(BookInfo.BookReceives))]
        public virtual BookInfo Book { get; set; }
        [ForeignKey(nameof(IssueId))]
        [InverseProperty(nameof(BookIssue.BookReceives))]
        public virtual BookIssue Issue { get; set; }
        [ForeignKey(nameof(OfficerId))]
        [InverseProperty(nameof(OfficerInfo.BookReceives))]
        public virtual OfficerInfo Officer { get; set; }
    }
}
