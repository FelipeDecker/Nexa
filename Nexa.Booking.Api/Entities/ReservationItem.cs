namespace Nexa.Booking.Api.Entities
{
    public class ReservationItem
    {
        public Guid Id { get; set; }

        public Guid BookingId { get; set; }

        public Guid TicketTypeId { get; set; }

        public int Quantidade { get; set; }

        public decimal ValorUnitario { get; set; }
    }
}
