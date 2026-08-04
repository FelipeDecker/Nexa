namespace Nexa.Catalog.Api.Models.Venues
{
    /// <summary>Represents a venue returned by the API.</summary>
    public sealed record VenueResponse(
        Guid Id,
        string Nome,
        string Endereco,
        int CapacidadeMaxima);
}
