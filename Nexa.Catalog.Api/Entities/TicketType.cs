namespace Nexa.Catalog.Api.Entities
{
    public class TicketType
    {
        public Guid Id { get; set; }

        public Guid ShowId { get; set; }

        public string Nome { get; set; }

        public decimal Preco { get; set; }

        public int QuantidadeTotal { get; set; }

        public int QuantidadeDisponivel { get; set; }
    }
}
