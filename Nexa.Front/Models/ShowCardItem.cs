using System;

namespace Nexa.Front.Models
{
    public sealed record ShowCardItem(
        Guid Id,
        string Nome,
        string Subtitulo,
        string ImageUrl,
        string Preco);
}
