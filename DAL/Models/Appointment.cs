using System.ComponentModel.DataAnnotations;

namespace EgyptionPioneersProject.Models
{
    public class Appointment
    {
        public int Ap_Id { get; set; }

        public DateTime A_Date { get; set; }
        public TimeSpan A_Time { get; set; }
        public string? A_Status { get; set; } = "Available";

        // FK
        public int? P_Id { get; set; }
        public Patient? Patient { get; set; }

        public int D_Id { get; set; }
        public Doctor Doctor { get; set; }
    }
}
