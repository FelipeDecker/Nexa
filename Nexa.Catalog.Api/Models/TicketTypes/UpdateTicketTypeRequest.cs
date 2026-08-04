using System.ComponentModel.DataAnnotations;

namespace Nexa.Catalog.Api.Models.TicketTypes
{
    /// <summary>Payload for updating an existing ticket type.</summary>
    public sealed record UpdateTicketTypeRequest
    {
        [Required, MaxLength(200)]
        public required string Nome { get; init; }

        [Range(0.01, 999999.99)]
        public required decimal Preco { get; init; }

        [Range(0, int.MaxValue)]
        public required int QuantidadeTotal { get; init; }

        [Range(0, int.MaxValue)]
        public required int QuantidadeDisponivel { get; init; }
    }
}
