using System;
using System.Collections.Generic;
using FP_DormitoryManagement.System.Models;
using Microsoft.EntityFrameworkCore;

namespace FP_DormitoryManagement.System.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Announcement> Announcements { get; set; }

    public virtual DbSet<Complaint> Complaints { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Paymenttype> Paymenttypes { get; set; }

    public virtual DbSet<Resident> Residents { get; set; }

    public virtual DbSet<Room> Rooms { get; set; }

    public virtual DbSet<Roomassignment> Roomassignments { get; set; }

    public virtual DbSet<Roomtype> Roomtypes { get; set; }

    public virtual DbSet<Visitor> Visitors { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.HasKey(e => e.AnnouncementsId).HasName("PRIMARY");

            entity.ToTable("announcements");

            entity.Property(e => e.AnnouncementsId)
                .HasColumnType("int(11)")
                .HasColumnName("AnnouncementsID");
            entity.Property(e => e.Content).HasColumnType("text");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.PublishDate)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Published'")
                .HasColumnType("enum('Published','Draft','Archived')");
            entity.Property(e => e.Title).HasMaxLength(150);
        });

        modelBuilder.Entity<Complaint>(entity =>
        {
            entity.HasKey(e => e.ComplaintId).HasName("PRIMARY");

            entity.ToTable("complaints");

            entity.HasIndex(e => e.ResidentId, "fk_complaints_resident");

            entity.Property(e => e.ComplaintId)
                .HasColumnType("int(11)")
                .HasColumnName("ComplaintID");
            entity.Property(e => e.AdminResponse).HasColumnType("text");
            entity.Property(e => e.ComplaintDate)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime");
            entity.Property(e => e.ComplaintDescription).HasColumnType("text");
            entity.Property(e => e.ComplaintTitle).HasMaxLength(150);
            entity.Property(e => e.ResidentId)
                .HasColumnType("int(11)")
                .HasColumnName("ResidentID");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Pending'")
                .HasColumnType("enum('Pending','In Progress','Resolved')");

            entity.HasOne(d => d.Resident).WithMany(p => p.Complaints)
                .HasForeignKey(d => d.ResidentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_complaints_resident");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PRIMARY");

            entity.ToTable("payments");

            entity.HasIndex(e => e.ResidentId, "fk_payments_resident");

            entity.HasIndex(e => e.PaymentTypeId, "fk_payments_type");

            entity.Property(e => e.PaymentId)
                .HasColumnType("int(11)")
                .HasColumnName("PaymentID");
            entity.Property(e => e.Amount).HasPrecision(12, 2);
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.PaymentMethod).HasColumnType("enum('Cash','Bank Transfer','E-Wallet')");
            entity.Property(e => e.PaymentStatus)
                .HasDefaultValueSql("'Pending'")
                .HasColumnType("enum('Pending','Paid','Overdue')");
            entity.Property(e => e.PaymentTypeId)
                .HasColumnType("int(11)")
                .HasColumnName("PaymentTypeID");
            entity.Property(e => e.ResidentId)
                .HasColumnType("int(11)")
                .HasColumnName("ResidentID");

            entity.HasOne(d => d.PaymentType).WithMany(p => p.Payments)
                .HasForeignKey(d => d.PaymentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_payments_type");

            entity.HasOne(d => d.Resident).WithMany(p => p.Payments)
                .HasForeignKey(d => d.ResidentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_payments_resident");
        });

        modelBuilder.Entity<Paymenttype>(entity =>
        {
            entity.HasKey(e => e.PaymentTypeId).HasName("PRIMARY");

            entity.ToTable("paymenttypes");

            entity.Property(e => e.PaymentTypeId)
                .HasColumnType("int(11)")
                .HasColumnName("PaymentTypeID");
            entity.Property(e => e.Amount).HasPrecision(12, 2);
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.TypeName).HasMaxLength(100);
        });

        modelBuilder.Entity<Resident>(entity =>
        {
            entity.HasKey(e => e.ResidentId).HasName("PRIMARY");

            entity.ToTable("residents");

            entity.HasIndex(e => e.StudentId, "StudentID").IsUnique();

            entity.Property(e => e.ResidentId)
                .HasColumnType("int(11)")
                .HasColumnName("ResidentID");
            entity.Property(e => e.Address).HasColumnType("text");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasColumnType("enum('Male','Female')");
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Active'")
                .HasColumnType("enum('Active','Inactive')");
            entity.Property(e => e.StudentId)
                .HasMaxLength(30)
                .HasColumnName("StudentID");
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(e => e.RoomId).HasName("PRIMARY");

            entity.ToTable("rooms");

            entity.HasIndex(e => e.RoomNumber, "RoomNumber").IsUnique();

            entity.HasIndex(e => e.RoomTypeId, "fk_rooms_roomtypes");

            entity.Property(e => e.RoomId)
                .HasColumnType("int(11)")
                .HasColumnName("RoomID");
            entity.Property(e => e.Floor).HasColumnType("int(11)");
            entity.Property(e => e.RoomNumber).HasMaxLength(50);
            entity.Property(e => e.RoomTypeId)
                .HasColumnType("int(11)")
                .HasColumnName("RoomTypeID");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Available'")
                .HasColumnType("enum('Available','Occupied','Maintenance')");

            entity.HasOne(d => d.RoomType).WithMany(p => p.Rooms)
                .HasForeignKey(d => d.RoomTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_rooms_roomtypes");
        });

        modelBuilder.Entity<Roomassignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PRIMARY");

            entity.ToTable("roomassignments");

            entity.HasIndex(e => e.ResidentId, "fk_assignment_resident");

            entity.HasIndex(e => e.RoomId, "fk_assignment_room");

            entity.Property(e => e.AssignmentId)
                .HasColumnType("int(11)")
                .HasColumnName("AssignmentID");
            entity.Property(e => e.ResidentId)
                .HasColumnType("int(11)")
                .HasColumnName("ResidentID");
            entity.Property(e => e.RoomId)
                .HasColumnType("int(11)")
                .HasColumnName("RoomID");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Active'")
                .HasColumnType("enum('Active','Completed')");

            entity.HasOne(d => d.Resident).WithMany(p => p.Roomassignments)
                .HasForeignKey(d => d.ResidentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_assignment_resident");

            entity.HasOne(d => d.Room).WithMany(p => p.Roomassignments)
                .HasForeignKey(d => d.RoomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_assignment_room");
        });

        modelBuilder.Entity<Roomtype>(entity =>
        {
            entity.HasKey(e => e.RoomTypeId).HasName("PRIMARY");

            entity.ToTable("roomtypes");

            entity.Property(e => e.RoomTypeId)
                .HasColumnType("int(11)")
                .HasColumnName("RoomTypeID");
            entity.Property(e => e.Capacity).HasColumnType("int(11)");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.MonthlyPrice).HasPrecision(12, 2);
            entity.Property(e => e.TypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<Visitor>(entity =>
        {
            entity.HasKey(e => e.VisitorsId).HasName("PRIMARY");

            entity.ToTable("visitors");

            entity.HasIndex(e => e.ResidentId, "fk_visitors_resident");

            entity.Property(e => e.VisitorsId)
                .HasColumnType("int(11)")
                .HasColumnName("VisitorsID");
            entity.Property(e => e.CheckInTime).HasColumnType("time");
            entity.Property(e => e.CheckOutTime).HasColumnType("time");
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Purpose).HasColumnType("text");
            entity.Property(e => e.Relationship).HasMaxLength(50);
            entity.Property(e => e.ResidentId)
                .HasColumnType("int(11)")
                .HasColumnName("ResidentID");
            entity.Property(e => e.VisitorsName).HasMaxLength(100);

            entity.HasOne(d => d.Resident).WithMany(p => p.Visitors)
                .HasForeignKey(d => d.ResidentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_visitors_resident");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
