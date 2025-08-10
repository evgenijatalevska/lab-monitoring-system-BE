namespace DeviceManagerAPI.Models
{
    public class Device
    {
        public int Id { get; set; }  // Primary key
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = "Offline";
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
