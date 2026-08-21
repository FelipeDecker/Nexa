namespace Nexa.Notification.Api.Entities
{
    public class Notification
    {
        public Guid Id { get; set; }

        public Guid CorrelationId { get; set; }

        public string Recipient { get; set; }

        public NotificationType Type { get; set; }

        public NotificationStatus Status { get; set; }

        public int RetryCount { get; set; }

        public string ErrorDetails { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime SentAt { get; set; }
    }
}
