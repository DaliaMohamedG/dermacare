using EgyptionPioneersProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(a => a.Ap_Id);

        builder.Property(a => a.A_Date).IsRequired();
        builder.Property(a => a.A_Time).IsRequired();
        builder.Property(a => a.A_Status).HasMaxLength(50);

        builder.HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.P_Id);

        builder.HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.D_Id);

        builder.HasData(GenerateSlots());
    }

    private List<Appointment> GenerateSlots()
    {
        var list = new List<Appointment>();
        int id = 1;

        var start = new DateTime(2025, 1, 1);
        var end = start.AddDays(5);

        TimeSpan[] times =
        {
            new TimeSpan(10,0,0),
            new TimeSpan(12,0,0),
            new TimeSpan(14,0,0)
        };

        for (int doctorId = 1; doctorId <= 10; doctorId++)
        {
            for (var date = start; date < end; date = date.AddDays(1))
            {
                foreach (var t in times)
                {
                    list.Add(new Appointment
                    {
                        Ap_Id = id++,
                        D_Id = doctorId,
                        A_Date = date,
                        A_Time = t,
                        A_Status = "Available",
                        P_Id = null
                    });
                }
            }
        }

        return list;
    }
}
