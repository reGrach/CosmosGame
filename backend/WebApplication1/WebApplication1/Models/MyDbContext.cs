using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<Stage> Stages { get; set; }

    public virtual DbSet<StageInTrek> StageInTreks { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<Trek> Treks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=cosmos2;Username=postgres;Password=postgres");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_games");

            entity.ToTable("game");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Date)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("date");
            entity.Property(e => e.FinishTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("finish_time");
            entity.Property(e => e.StartTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_time");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<Stage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_stages");

            entity.ToTable("stage");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Speakers).HasColumnName("speakers");
            entity.Property(e => e.Title).HasColumnName("title");
        });

        modelBuilder.Entity<StageInTrek>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_stage_in_treks");

            entity.ToTable("stage_in_trek");

            entity.HasIndex(e => e.GameId, "ix_stage_in_treks_game_id");

            entity.HasIndex(e => e.TeamId, "ix_stage_in_treks_team_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.Score).HasColumnName("score");
            entity.Property(e => e.TeamId).HasColumnName("team_id");

            entity.HasOne(d => d.Game).WithMany(p => p.StageInTreks)
                .HasForeignKey(d => d.GameId)
                .HasConstraintName("fk_stage_in_treks_games_game_id");

            entity.HasOne(d => d.Team).WithMany(p => p.StageInTreks)
                .HasForeignKey(d => d.TeamId)
                .HasConstraintName("fk_stage_in_treks_teams_team_id");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_teams");

            entity.ToTable("team");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Score).HasColumnName("score");
        });

        modelBuilder.Entity<Trek>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_treks");

            entity.ToTable("trek");

            entity.HasIndex(e => e.StagInTrekId, "ix_treks_stag_in_trek_id");

            entity.HasIndex(e => e.StageId, "ix_treks_stage_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OrderNumber).HasColumnName("order_number");
            entity.Property(e => e.StagInTrekId).HasColumnName("stag_in_trek_id");
            entity.Property(e => e.StageId).HasColumnName("stage_id");

            entity.HasOne(d => d.StagInTrek).WithMany(p => p.Treks)
                .HasForeignKey(d => d.StagInTrekId)
                .HasConstraintName("fk_treks_stage_in_treks_stag_in_trek_id");

            entity.HasOne(d => d.Stage).WithMany(p => p.Treks)
                .HasForeignKey(d => d.StageId)
                .HasConstraintName("fk_treks_stages_stage_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
