namespace Nexa.Catalog.Api.Entities
{
    public class Show
    {
        public Guid Id { get; set; }

        public string Nome { get; set; }

        public string Descricao { get; set; }

        public DateTime DataHora { get; set; }

        public Guid LocalId { get; set; }
    }
}
