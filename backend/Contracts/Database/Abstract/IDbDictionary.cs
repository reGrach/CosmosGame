namespace CosmosGame.Contracts.Database.Abstract;

public interface IDbDictionary : IDbEntity
{
    string Name { get; set; }
}