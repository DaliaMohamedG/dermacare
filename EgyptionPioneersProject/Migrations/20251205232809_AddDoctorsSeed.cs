using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EgyptionPioneersProject.Migrations
{
    /// <inheritdoc />
    public partial class AddDoctorsSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "D_Id", "D_Email", "D_Experience", "D_Name", "D_Pass", "D_Specialization", "D_Working_Hour" },
                values: new object[,]
                {
                    { 1, "ahmed.hassan@dermacare.com", "10 years", "Dr. Ahmed Hassan", "123456", "Dermatology", "Sat–Thu | 10am–4pm" },
                    { 2, "sara.ibrahim@dermacare.com", "8 years", "Dr. Sara Ibrahim", "123456", "Cosmetic Dermatology", "Sun–Thu | 1pm–7pm" },
                    { 3, "mona.shenawy@dermacare.com", "12 years", "Dr. Mona El-Shenawy", "123456", "Laser Treatment", "Sat–Wed | 11am–5pm" },
                    { 4, "youssef.adel@dermacare.com", "7 years", "Dr. Youssef Adel", "123456", "Acne & Scarring", "Mon–Fri | 10am–6pm" },
                    { 5, "mariam.samir@dermacare.com", "9 years", "Dr. Mariam Samir", "123456", "Hair Loss Treatment", "Sat–Thu | 9am–3pm" },
                    { 6, "karim.lotfy@dermacare.com", "5 years", "Dr. Karim Lotfy", "123456", "Skin Allergies", "Sun–Wed | 2pm–8pm" },
                    { 7, "neveen.amin@dermacare.com", "11 years", "Dr. Neveen Amin", "123456", "Pediatric Dermatology", "Sat–Tue | 10am–4pm" },
                    { 8, "omar.tarek@dermacare.com", "13 years", "Dr. Omar Tarek", "123456", "Psoriasis & Eczema", "Sun–Thu | 12pm–6pm" },
                    { 9, "rania.fouad@dermacare.com", "6 years", "Dr. Rania Fouad", "123456", "Skin Rejuvenation", "Mon–Fri | 3pm–9pm" },
                    { 10, "hany.makram@dermacare.com", "15 years", "Dr. Hany Makram", "123456", "Dermatologic Surgery", "Sat–Thu | 9am–5pm" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "D_Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "D_Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "D_Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "D_Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "D_Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "D_Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "D_Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "D_Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "D_Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Doctors",
                keyColumn: "D_Id",
                keyValue: 10);
        }
    }
}
