namespace Nexa.Payment.Api.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }

        public Guid BookingId { get; set; }

        public PaymentStatus Status { get; set; }

        public decimal ValorTotal { get; set; }

        public DateTime DataProcessamento { get; set; }

        public string GatewayTransactionId { get; set; }
    }
}
