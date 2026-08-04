namespace Nexa.Catalog.Api.Models.TicketTypes
{
    /// <summary>Represents a ticket type returned by the API.</summary>
    public sealed record TicketTypeResponse(
        Guid Id,
        Guid ShowId,
        string Nome,
        decimal Preco,
        int QuantidadeTotal,
        int QuantidadeDisponivel);
}
