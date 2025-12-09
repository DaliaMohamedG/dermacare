using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EgyptionPioneersProject.Models;

namespace EgyptionPioneersProject.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(d => d.D_Id);

            builder.Property(d => d.D_Name).IsRequired().HasMaxLength(100);
            builder.Property(d => d.D_Email).IsRequired().HasMaxLength(150);
            builder.Property(d => d.D_Pass).IsRequired();
            builder.Property(d => d.D_Specialization).HasMaxLength(150);
            builder.Property(d => d.D_Experience).HasMaxLength(100);
            builder.Property(d => d.D_Working_Hour).HasMaxLength(100);

            builder.HasData(
                new Doctor { D_Id = 1, D_Name = "Dr. Ahmed Hassan", D_Email = "ahmed.hassan@dermacare.com", D_Pass = "123456", D_Specialization = "Dermatology", D_Experience = "10 years", D_Working_Hour = "Sat–Thu | 10am–4pm" },
                new Doctor { D_Id = 2, D_Name = "Dr. Sara Ibrahim", D_Email = "sara.ibrahim@dermacare.com", D_Pass = "123456", D_Specialization = "Cosmetic Dermatology", D_Experience = "8 years", D_Working_Hour = "Sun–Thu | 1pm–7pm" },
                new Doctor { D_Id = 3, D_Name = "Dr. Mona El-Shenawy", D_Email = "mona.shenawy@dermacare.com", D_Pass = "123456", D_Specialization = "Laser Treatment", D_Experience = "12 years", D_Working_Hour = "Sat–Wed | 11am–5pm" },
                new Doctor { D_Id = 4, D_Name = "Dr. Youssef Adel", D_Email = "youssef.adel@dermacare.com", D_Pass = "123456", D_Specialization = "Acne & Scarring", D_Experience = "7 years", D_Working_Hour = "Mon–Fri | 10am–6pm" },
                new Doctor { D_Id = 5, D_Name = "Dr. Mariam Samir", D_Email = "mariam.samir@dermacare.com", D_Pass = "123456", D_Specialization = "Hair Loss Treatment", D_Experience = "9 years", D_Working_Hour = "Sat–Thu | 9am–3pm" },
                new Doctor { D_Id = 6, D_Name = "Dr. Karim Lotfy", D_Email = "karim.lotfy@dermacare.com", D_Pass = "123456", D_Specialization = "Skin Allergies", D_Experience = "5 years", D_Working_Hour = "Sun–Wed | 2pm–8pm" },
                new Doctor { D_Id = 7, D_Name = "Dr. Neveen Amin", D_Email = "neveen.amin@dermacare.com", D_Pass = "123456", D_Specialization = "Pediatric Dermatology", D_Experience = "11 years", D_Working_Hour = "Sat–Tue | 10am–4pm" },
                new Doctor { D_Id = 8, D_Name = "Dr. Omar Tarek", D_Email = "omar.tarek@dermacare.com", D_Pass = "123456", D_Specialization = "Psoriasis & Eczema", D_Experience = "13 years", D_Working_Hour = "Sun–Thu | 12pm–6pm" },
                new Doctor { D_Id = 9, D_Name = "Dr. Rania Fouad", D_Email = "rania.fouad@dermacare.com", D_Pass = "123456", D_Specialization = "Skin Rejuvenation", D_Experience = "6 years", D_Working_Hour = "Mon–Fri | 3pm–9pm" },
                new Doctor { D_Id = 10, D_Name = "Dr. Hany Makram", D_Email = "hany.makram@dermacare.com", D_Pass = "123456", D_Specialization = "Dermatologic Surgery", D_Experience = "15 years", D_Working_Hour = "Sat–Thu | 9am–5pm" }
            );
        }
    }
}
