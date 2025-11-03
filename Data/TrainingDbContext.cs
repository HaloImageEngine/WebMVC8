using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebMVC8.Models;

namespace WebMVC8.Data;

public partial class TrainingDbContext : DbContext
{
    public TrainingDbContext()
    {
    }

    public TrainingDbContext(DbContextOptions<TrainingDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AnswerResponse> AnswerResponses { get; set; }

    public virtual DbSet<Categories> Categories { get; set; }


    public virtual DbSet<Questions> Questions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=EMPIREONE-PC\\SQLEXPRESS;Database=TrainingDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnswerResponse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AnswerRe__3214EC071ED998B2");

            entity.ToTable("AnswerResponse");

            entity.Property(e => e.Answer)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.AnswerValid)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.Category)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Question)
                .HasMaxLength(400)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Categories>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC07173876EA");

            entity.Property(e => e.Category)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Category");
            entity.Property(e => e.Description)
                .HasMaxLength(400)
                .IsUnicode(false);
            entity.Property(e => e.Sequence)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

       

        modelBuilder.Entity<Questions>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Question__3214EC070CBAE877");

            entity.Property(e => e.Answer)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.Category)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Question)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("Question");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
