using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Providence_Clinic_App.Models;

public partial class ProvidenceDbContext : DbContext
{
    public ProvidenceDbContext()
    {
    }

    public ProvidenceDbContext(DbContextOptions<ProvidenceDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Apparatus> Apparatuses { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<Medicine> Medicines { get; set; }

    public virtual DbSet<Seminar> Seminars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        => optionsBuilder.UseSqlServer("Server=DESKTOP-RCERKQ8\\SQLEXPRESS;Database=ProvidenceDB;User Id=sa;Password=ayanaptech;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Apparatus>(entity =>
        {
            entity.HasKey(e => e.AppId).HasName("PK__Apparatu__8E2CF7D92D178029");

            entity.ToTable("Apparatus");

            entity.HasIndex(e => e.AppCode, "UQ__Apparatu__29493F8662FBB5AE").IsUnique();

            entity.Property(e => e.AppId).HasColumnName("AppID");
            entity.Property(e => e.AppCode).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Active");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PK__Feedback__6A4BEDF6A074503B");

            entity.Property(e => e.FeedbackId).HasColumnName("FeedbackID");
            entity.Property(e => e.ClinicName).HasMaxLength(100);
            entity.Property(e => e.SubmittedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserName).HasMaxLength(100);
        });

        modelBuilder.Entity<Medicine>(entity =>
        {
            entity.HasKey(e => e.MedId).HasName("PK__Medicine__EB77FC36D59FD822");

            entity.HasIndex(e => e.MedCode, "UQ__Medicine__B7F948735CBBECB1").IsUnique();

            entity.Property(e => e.MedId).HasColumnName("MedID");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.MedCode).HasMaxLength(50);
            entity.Property(e => e.MedName).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StockQuantity).HasDefaultValue(0);
        });

        modelBuilder.Entity<Seminar>(entity =>
        {
            entity.HasKey(e => e.SeminarId).HasName("PK__Seminars__66BB893587DEC78A");

            entity.Property(e => e.SeminarId).HasColumnName("SeminarID");
            entity.Property(e => e.IsComputerized).HasDefaultValue(true);
            entity.Property(e => e.SeminarDate).HasColumnType("datetime");
            entity.Property(e => e.Speaker).HasMaxLength(100);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Venue)
                .HasMaxLength(100)
                .HasDefaultValue("Main Lab");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC517AB186");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E4204E0CEF").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("Staff");
            entity.Property(e => e.Username).HasMaxLength(50);
        });
        
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status).HasMaxLength(50).HasDefaultValue("Pending");
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(e => e.Id);

            
            entity.HasOne(d => d.Medicine)
                  .WithMany()
                  .HasForeignKey(d => d.MedicineId)
                  .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Order)
                  .WithMany(p => p.OrderDetails)
                  .HasForeignKey(d => d.OrderId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
