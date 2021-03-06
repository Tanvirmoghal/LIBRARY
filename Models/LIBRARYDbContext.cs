using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace LIBRARY.Models
{
    public partial class LIBRARYDbContext : DbContext
    {
        public LIBRARYDbContext()
        {
        }

        public LIBRARYDbContext(DbContextOptions<LIBRARYDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<BookInfo> BookInfos { get; set; }
        public virtual DbSet<BookIssue> BookIssues { get; set; }
        public virtual DbSet<BookReceive> BookReceives { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<DamageInfo> DamageInfos { get; set; }
        public virtual DbSet<Designation> Designations { get; set; }
        public virtual DbSet<OfficerInfo> OfficerInfos { get; set; }
        public virtual DbSet<Purchase> Purchases { get; set; }
        public virtual DbSet<Section> Sections { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=LAPTOP-DKRFLHOG\\TNVRMSSQL;Database=LMSDB;User ID=sa;Password=2020;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<BookInfo>(entity =>
            {
                entity.Property(e => e.BookId).ValueGeneratedNever();

                entity.HasOne(d => d.CatagoryNavigation)
                    .WithMany(p => p.BookInfos)
                    .HasForeignKey(d => d.Catagory)
                    .HasConstraintName("FK_BookInfo_Category");
            });

            modelBuilder.Entity<BookIssue>(entity =>
            {
                entity.Property(e => e.IssueId).ValueGeneratedNever();

                entity.HasOne(d => d.Book)
                    .WithMany(p => p.BookIssues)
                    .HasForeignKey(d => d.BookId)
                    .HasConstraintName("FK_BookIssue_BookInfo");

                entity.HasOne(d => d.Officer)
                    .WithMany(p => p.BookIssues)
                    .HasForeignKey(d => d.OfficerId)
                    .HasConstraintName("FK_BookIssue_OfficerInfo");
            });

            modelBuilder.Entity<BookReceive>(entity =>
            {
                entity.Property(e => e.ReceiveId).ValueGeneratedNever();

                entity.HasOne(d => d.Book)
                    .WithMany(p => p.BookReceives)
                    .HasForeignKey(d => d.BookId)
                    .HasConstraintName("FK_BookReceive_BookInfo");

                entity.HasOne(d => d.Issue)
                    .WithMany(p => p.BookReceives)
                    .HasForeignKey(d => d.IssueId)
                    .HasConstraintName("FK_BookReceive_BookIssue");

                entity.HasOne(d => d.Officer)
                    .WithMany(p => p.BookReceives)
                    .HasForeignKey(d => d.OfficerId)
                    .HasConstraintName("FK_BookReceive_OfficerInfo");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(e => e.CategoryId).ValueGeneratedNever();
            });

            modelBuilder.Entity<DamageInfo>(entity =>
            {
                entity.Property(e => e.DamageId).ValueGeneratedNever();

                entity.HasOne(d => d.Book)
                    .WithMany(p => p.DamageInfos)
                    .HasForeignKey(d => d.BookId)
                    .HasConstraintName("FK_DamageInfo_BookInfo");
            });

            modelBuilder.Entity<Designation>(entity =>
            {
                entity.Property(e => e.DesignationId).ValueGeneratedNever();
            });

            modelBuilder.Entity<OfficerInfo>(entity =>
            {
                entity.Property(e => e.OfficerId).ValueGeneratedNever();

                entity.HasOne(d => d.Designation)
                    .WithMany(p => p.OfficerInfos)
                    .HasForeignKey(d => d.DesignationId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_OfficerInfo_Designation");

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.OfficerInfos)
                    .HasForeignKey(d => d.SectionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_OfficerInfo_Section");
            });

            modelBuilder.Entity<Purchase>(entity =>
            {
                entity.Property(e => e.PurchaseId).ValueGeneratedNever();

                entity.HasOne(d => d.Book)
                    .WithMany(p => p.Purchases)
                    .HasForeignKey(d => d.BookId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Purchase_BookInfo");
            });

            modelBuilder.Entity<Section>(entity =>
            {
                entity.Property(e => e.SectionId).ValueGeneratedNever();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
