using CosmosGame.Contracts.Database;
using Microsoft.EntityFrameworkCore;

namespace CosmosGame.DAL;

public class CosmosGameContext(DbContextOptions<CosmosGameContext> options) : DbContext(options)
{
    public DbSet<Stage> Stages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var dbContextType = typeof(CosmosGameContext);
        modelBuilder.ApplyConfigurationsFromAssembly(
            dbContextType.Assembly,
            p =>
                p.Namespace is not null
                && dbContextType.Namespace is not null
                && p.Namespace.StartsWith(dbContextType.Namespace));

        base.OnModelCreating(modelBuilder);
    }
}

