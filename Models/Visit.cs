using System;

namespace AppointmentManagement.Models
{
    public class VisitRecord
    {
        public int Id { get; set; }
        public string MedicalNo { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Doctor { get; set; } = string.Empty;
        public string Type { get; set; } = "线下";
        public int VisitCount { get; set; }
        public int PrescriptionDays { get; set; }
        public decimal RegisterFee { get; set; }
        public string RefundStatus { get; set; } = "未退费";
        public DateTime VisitTime { get; set; } = DateTime.Now;
        public int FollowUpDays { get; set; }
    }
}
