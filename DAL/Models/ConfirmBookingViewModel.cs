using System;

namespace EgyptionPioneersProject.Models
{
    public class ConfirmBookingViewModel
    {
        public int AppointmentId { get; set; }
        public string DoctorName { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public int BookingNumber { get; set; }
    }
}
