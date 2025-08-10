using System;
using System.ComponentModel.DataAnnotations;

namespace DeviceManagerAPI.Models
{
    public class DeviceHistoryRecord
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; }= string.Empty;
        public string EventType { get; set; }= string.Empty;
        public string StatusChange { get; set; }= string.Empty;
        public DateTime Time { get; set; }
    }
}