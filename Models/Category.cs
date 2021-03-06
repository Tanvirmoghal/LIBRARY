using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace LIBRARY.Models
{
    [Table("Category")]
    public partial class Category
    {
        public Category()
        {
            BookInfos = new HashSet<BookInfo>();
        }

        [Key]
        [Column("CategoryID")]
        public int CategoryId { get; set; }
        [Required]
        [DisplayName("Category Name")]
        public string CategoryName { get; set; }

        [InverseProperty(nameof(BookInfo.CatagoryNavigation))]
        public virtual ICollection<BookInfo> BookInfos { get; set; }
    }
}
