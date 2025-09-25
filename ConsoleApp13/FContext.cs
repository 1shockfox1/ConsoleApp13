using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp13;

public partial class FContext : DbContext
{
    public FContext()
    {
    }

    public FContext(DbContextOptions<FContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<PublishingHouse> PublishingHouses { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=TeacherPC;Initial Catalog=f;User ID=user9;Password=user9;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.CodeAuthor).HasName("Authors_PK");

            entity.Property(e => e.CodeAuthor)
                .ValueGeneratedNever()
                .HasColumnName("Code_author");
            entity.Property(e => e.NameAuthor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Name_author");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.CodeBook).HasName("BOOKS_PK");

            entity.Property(e => e.CodeBook)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Code_BOOK");
            entity.Property(e => e.CodeAuthor).HasColumnName("Code_author");
            entity.Property(e => e.CodePublish).HasColumnName("Code_publish");
            entity.Property(e => e.TitleBook)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Title_book");

            entity.HasOne(d => d.CodeAuthorNavigation).WithMany(p => p.Books)
                .HasForeignKey(d => d.CodeAuthor)
                .HasConstraintName("BOOKS_Authors_FK");

            entity.HasOne(d => d.CodePublishNavigation).WithMany(p => p.Books)
                .HasForeignKey(d => d.CodePublish)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Books_Publishing_house_FK");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(e => e.CodeDelivery).HasName("Deliveries_PK");

            entity.Property(e => e.CodeDelivery)
                .ValueGeneratedNever()
                .HasColumnName("Code_delivery");
            entity.Property(e => e.Address)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Inn)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("INN");
            entity.Property(e => e.NameCompany)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Name_company");
            entity.Property(e => e.NameDelivery)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Name_delivery");
            entity.Property(e => e.Phone).HasColumnType("numeric(38, 0)");
        });

        modelBuilder.Entity<PublishingHouse>(entity =>
        {
            entity.HasKey(e => e.CodePublish).HasName("Publishing_house_PK");

            entity.ToTable("Publishing_house");

            entity.Property(e => e.CodePublish)
                .ValueGeneratedNever()
                .HasColumnName("Code_publish");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Publish)
                .HasMaxLength(100)
                .IsUnicode(false)
                .IsFixedLength();
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasKey(e => e.CodePurchase).HasName("Purchases_PK");

            entity.Property(e => e.CodePurchase)
                .ValueGeneratedNever()
                .HasColumnName("Code_purchase");
            entity.Property(e => e.CodeBook).HasColumnName("Code_BOOK");
            entity.Property(e => e.CodeDelivery).HasColumnName("Code_delivery");
            entity.Property(e => e.Cost).HasColumnType("money");
            entity.Property(e => e.DateOrder)
                .HasColumnType("datetime")
                .HasColumnName("Date_order");
            entity.Property(e => e.TypePurchase).HasColumnName("Type_purchase");

            entity.HasOne(d => d.CodeDeliveryNavigation).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.CodeDelivery)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Purchases_Deliveries_FK");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
