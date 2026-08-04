using System.ComponentModel.DataAnnotations;

namespace Nexa.Catalog.Api.Models.Venues
{
    /// <summary>Payload for updating an existing venue.</summary>
    public sealed record UpdateVenueRequest
    {
        [Required, MaxLength(200)]
        public required string Nome { get; init; }

        [Required, MaxLength(300)]
        public required string Endereco { get; init; }

        [Range(1, int.MaxValue)]
        public required int CapacidadeMaxima { get; init; }
    }
}
