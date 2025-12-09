using EgyptionPioneersProject.Models;
using System.ComponentModel.DataAnnotations;

public class AvailableSlot
{
    [Key]   
    public int SlotId { get; set; }

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; }

    public DateTime Date { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public bool IsBooked { get; set; }
}
