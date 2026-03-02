using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class AlienDbContext : DbContext
{
    public AlienDbContext(DbContextOptions<AlienDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<refresh_token> refresh_tokens { get; set; }

    public virtual DbSet<user> users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<refresh_token>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.user_id, "fk_refresh_user");

            entity.HasIndex(e => e.replaced_by_token_id, "fk_replaced_token");

            entity.HasIndex(e => e.token_hash, "token_hash").IsUnique();

            entity.Property(e => e.absolute_expiry_date).HasColumnType("datetime");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.expiry_date).HasColumnType("datetime");
            entity.Property(e => e.revoked_at).HasColumnType("datetime");
            entity.Property(e => e.token_hash).HasMaxLength(500);

            entity.HasOne(d => d.replaced_by_token).WithMany(p => p.Inversereplaced_by_token)
                .HasForeignKey(d => d.replaced_by_token_id)
                .HasConstraintName("fk_replaced_token");

            entity.HasOne(d => d.user).WithMany(p => p.refresh_tokens)
                .HasForeignKey(d => d.user_id)
                .HasConstraintName("fk_refresh_user");
        });

        modelBuilder.Entity<user>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.email, "email").IsUnique();

            entity.HasIndex(e => e.username, "username").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.is_active)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.password_hash).HasMaxLength(255);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime");
            entity.Property(e => e.username).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
