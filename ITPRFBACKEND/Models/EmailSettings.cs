namespace ITPRFBACKEND.Models
{
    public class EmailSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FromEmail { get; set; } = null!;
        public string? FromName { get; set; }
        public bool EnableSSL { get; set; }
    }
}
