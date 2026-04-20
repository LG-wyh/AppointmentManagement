using System;

namespace AppointmentManagement.Models
{
    public class FollowUpRecord
    {
        public int Id { get; set; }
        public string MedicalNo { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Wechat { get; set; } = string.Empty;
        public int FollowUpCount { get; set; }
        public DateTime FollowUpTime { get; set; } = DateTime.Now;
        public string Content { get; set; } = string.Empty;
        public bool IsFollowed { get; set; }
    }
}
