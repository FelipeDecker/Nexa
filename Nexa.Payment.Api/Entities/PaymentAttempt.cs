namespace Nexa.Payment.Api.Entities
{
    public class PaymentAttempt
    {
        public Guid Id { get; set; }

        public Guid PaymentId { get; set; }

        public string MotivoFalha { get; set; }

        public DateTime DataTentativa { get; set; }
    }
}
