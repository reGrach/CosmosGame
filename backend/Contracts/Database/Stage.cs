using CosmosGame.Contracts.Database.Abstract;

namespace CosmosGame.Contracts.Database;

public class Stage : IDbEntity
{
    public long Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Speakers { get; set; }
}
