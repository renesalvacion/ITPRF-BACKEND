namespace ITPRFBACKEND.Models
{
    public class NotifMessage
    {
        public string Title { get; set; }
        public string Message { get; set; }

        public string ProjectType { get; set; }
        public string SystemName { get; set; }
        public string Type { get; set; } // "info" | "success" | "warning" | "error"
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
