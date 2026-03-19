using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace ConsoleApp1
{
    class CosmosContext : DbContext
    {
        public CosmosContext()
        {
        
        }
        public CosmosContext(DbContextOptions<CosmosContext> options)
            : base(options)
        {
        }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Stage> Stages { get; set; }
        public DbSet<Trek> Treks { get; set; }
        public DbSet<StageInTrek> StageInTreks { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");

            modelBuilder.Entity<Team>().ToTable("team");
            modelBuilder.Entity<Stage>().ToTable("stage");
            modelBuilder.Entity<Game>().ToTable("game");
            modelBuilder.Entity<Trek>().ToTable("trek");
            modelBuilder.Entity<StageInTrek>().ToTable("stage_in_trek");

            base.OnModelCreating(modelBuilder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connString = "Host=localhost;Port=5432;Database=cosmos2;Username=postgres;Password=postgres";
            optionsBuilder.UseNpgsql(connString)
                         .UseSnakeCaseNamingConvention();
        }
    }
}
