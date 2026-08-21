namespace Nexa.Notification.Api.Entities
{
    public class NotificationTemplate
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Subject { get; set; }

        public string BodyTemplate { get; set; }
    }
}
