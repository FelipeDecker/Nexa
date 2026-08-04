using System.ComponentModel.DataAnnotations;

namespace Nexa.Catalog.Api.Models.Shows
{
    /// <summary>Payload for updating an existing show.</summary>
    public sealed record UpdateShowRequest
    {
        [Required, MaxLength(200)]
        public required string Nome { get; init; }

        [MaxLength(1000)]
        public string Descricao { get; init; }

        [Required]
        public required DateTimeOffset DataHora { get; init; }

        [Required]
        public required Guid LocalId { get; init; }
    }
}
