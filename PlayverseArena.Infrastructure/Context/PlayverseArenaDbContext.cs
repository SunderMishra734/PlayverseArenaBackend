using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PlayverseArena.Infrastructure;

namespace PlayverseArena.Infrastructure.Context;

public partial class PlayverseArenaDbContext : DbContext
{
    public PlayverseArenaDbContext(DbContextOptions<PlayverseArenaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Console> Consoles { get; set; }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Pricing> Pricings { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Console>(entity =>
        {
            entity.HasKey(e => e.ConsoleId).HasName("PK__Consoles__57EB91C2CCFEE285");

            entity.HasIndex(e => e.IsActive, "IX_Consoles_IsActive");

            entity.Property(e => e.ConsoleName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.GameId).HasName("PK__Games__2AB897FD0C922E70");

            entity.HasIndex(e => new { e.ConsoleId, e.IsActive }, "IX_Games_ConsoleId_IsActive");

            entity.HasIndex(e => new { e.ConsoleId, e.GameName }, "UQ_Games_ConsoleId_GameName").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.GameName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Console).WithMany(p => p.Games)
                .HasForeignKey(d => d.ConsoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Games_Consoles");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A3892CC1B7C");

            entity.HasIndex(e => new { e.PaymentStatus, e.CreatedAt }, "IX_Payments_PaymentStatus_CreatedAt").IsDescending(false, true);

            entity.HasIndex(e => e.TicketId, "IX_Payments_TicketId");

            entity.HasIndex(e => e.TransactionReference, "IX_Payments_TransactionReference")
                .IsUnique()
                .HasFilter("([TransactionReference] IS NOT NULL)");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.PaymentStatus).HasDefaultValue((byte)1);
            entity.Property(e => e.TransactionReference).HasMaxLength(150);

            entity.HasOne(d => d.Ticket).WithMany(p => p.Payments)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payments_Tickets");
        });

        modelBuilder.Entity<Pricing>(entity =>
        {
            entity.HasKey(e => e.PricingId).HasName("PK__Pricing__EC306B121FC6E6EF");

            entity.ToTable("Pricing");

            entity.HasIndex(e => new { e.ConsoleId, e.NumberOfPlayers }, "UQ_Pricing_Console_Players").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PricePerPersonPerHour).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Console).WithMany(p => p.Pricings)
                .HasForeignKey(d => d.ConsoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pricing_Consoles");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("PK__Tickets__712CC60748A8A67F");

            entity.HasIndex(e => new { e.ConsoleId, e.CreatedAt, e.TicketId }, "IX_Tickets_ConsoleId_CreatedAt").IsDescending(false, true, true);

            entity.HasIndex(e => new { e.CreatedAt, e.TicketId }, "IX_Tickets_CreatedAt").IsDescending();

            entity.HasIndex(e => new { e.GameId, e.CreatedAt, e.TicketId }, "IX_Tickets_GameId_CreatedAt").IsDescending(false, true, true);

            entity.HasIndex(e => new { e.PaymentStatus, e.CreatedAt, e.TicketId }, "IX_Tickets_PaymentStatus_CreatedAt").IsDescending(false, true, true);

            entity.HasIndex(e => new { e.TicketStatus, e.CreatedAt, e.TicketId }, "IX_Tickets_TicketStatus_CreatedAt").IsDescending(false, true, true);

            entity.HasIndex(e => e.TicketNumber, "UQ__Tickets__CBED06DA07AA5847").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.CustomerName).HasMaxLength(150);
            entity.Property(e => e.PaymentStatus).HasDefaultValue((byte)1);
            entity.Property(e => e.PricePerPersonPerHour).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TicketNumber).HasMaxLength(30);
            entity.Property(e => e.TicketStatus).HasDefaultValue((byte)1);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Console).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.ConsoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tickets_Consoles");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tickets_Users");

            entity.HasOne(d => d.Game).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tickets_Games");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C7F26C6E1");

            entity.HasIndex(e => e.IsActive, "IX_Users_IsActive");

            entity.HasIndex(e => new { e.Role, e.IsActive }, "IX_Users_Role_IsActive");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534A9EED5F0").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.Role).HasDefaultValue((byte)2);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
