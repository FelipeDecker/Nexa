namespace Nexa.Catalog.Api.Models.Shows
{
    /// <summary>Represents a show returned by the API.</summary>
    public sealed record ShowResponse(
        Guid Id,
        string Nome,
        string Descricao,
        DateTimeOffset DataHora,
        Guid LocalId);
}
