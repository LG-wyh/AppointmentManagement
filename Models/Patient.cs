using System;

namespace AppointmentManagement.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string UniqueNo { get; set; } = Guid.NewGuid().ToString("N")[..16];
        public string? MedicalNo { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Wechat { get; set; } = string.Empty;
        public DateTime AppointmentTime { get; set; }
        public string Source { get; set; } = string.Empty;
        public string Doctor { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }
}
