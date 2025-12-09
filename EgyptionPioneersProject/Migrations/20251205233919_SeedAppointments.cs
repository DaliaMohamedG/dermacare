using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EgyptionPioneersProject.Migrations
{
    /// <inheritdoc />
    public partial class SeedAppointments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "P_Id",
                table: "Appointments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "A_Status",
                table: "Appointments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Ap_Id", "A_Date", "A_Status", "A_Time", "D_Id", "P_Id" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 1, null },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 1, null },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 1, null },
                    { 4, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 1, null },
                    { 5, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 1, null },
                    { 6, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 1, null },
                    { 7, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 1, null },
                    { 8, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 1, null },
                    { 9, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 1, null },
                    { 10, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 1, null },
                    { 11, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 1, null },
                    { 12, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 1, null },
                    { 13, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 1, null },
                    { 14, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 1, null },
                    { 15, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 1, null },
                    { 16, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 2, null },
                    { 17, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 2, null },
                    { 18, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 2, null },
                    { 19, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 2, null },
                    { 20, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 2, null },
                    { 21, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 2, null },
                    { 22, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 2, null },
                    { 23, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 2, null },
                    { 24, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 2, null },
                    { 25, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 2, null },
                    { 26, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 2, null },
                    { 27, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 2, null },
                    { 28, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 2, null },
                    { 29, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 2, null },
                    { 30, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 2, null },
                    { 31, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 3, null },
                    { 32, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 3, null },
                    { 33, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 3, null },
                    { 34, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 3, null },
                    { 35, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 3, null },
                    { 36, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 3, null },
                    { 37, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 3, null },
                    { 38, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 3, null },
                    { 39, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 3, null },
                    { 40, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 3, null },
                    { 41, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 3, null },
                    { 42, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 3, null },
                    { 43, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 3, null },
                    { 44, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 3, null },
                    { 45, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 3, null },
                    { 46, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 4, null },
                    { 47, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 4, null },
                    { 48, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 4, null },
                    { 49, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 4, null },
                    { 50, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 4, null },
                    { 51, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 4, null },
                    { 52, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 4, null },
                    { 53, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 4, null },
                    { 54, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 4, null },
                    { 55, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 4, null },
                    { 56, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 4, null },
                    { 57, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 4, null },
                    { 58, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 4, null },
                    { 59, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 4, null },
                    { 60, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 4, null },
                    { 61, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 5, null },
                    { 62, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 5, null },
                    { 63, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 5, null },
                    { 64, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 5, null },
                    { 65, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 5, null },
                    { 66, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 5, null },
                    { 67, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 5, null },
                    { 68, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 5, null },
                    { 69, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 5, null },
                    { 70, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 5, null },
                    { 71, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 5, null },
                    { 72, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 5, null },
                    { 73, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 5, null },
                    { 74, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 5, null },
                    { 75, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 5, null },
                    { 76, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 6, null },
                    { 77, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 6, null },
                    { 78, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 6, null },
                    { 79, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 6, null },
                    { 80, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 6, null },
                    { 81, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 6, null },
                    { 82, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 6, null },
                    { 83, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 6, null },
                    { 84, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 6, null },
                    { 85, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 6, null },
                    { 86, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 6, null },
                    { 87, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 6, null },
                    { 88, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 6, null },
                    { 89, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 6, null },
                    { 90, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 6, null },
                    { 91, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 7, null },
                    { 92, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 7, null },
                    { 93, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 7, null },
                    { 94, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 7, null },
                    { 95, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 7, null },
                    { 96, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 7, null },
                    { 97, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 7, null },
                    { 98, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 7, null },
                    { 99, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 7, null },
                    { 100, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 7, null },
                    { 101, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 7, null },
                    { 102, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 7, null },
                    { 103, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 7, null },
                    { 104, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 7, null },
                    { 105, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 7, null },
                    { 106, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 8, null },
                    { 107, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 8, null },
                    { 108, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 8, null },
                    { 109, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 8, null },
                    { 110, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 8, null },
                    { 111, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 8, null },
                    { 112, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 8, null },
                    { 113, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 8, null },
                    { 114, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 8, null },
                    { 115, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 8, null },
                    { 116, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 8, null },
                    { 117, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 8, null },
                    { 118, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 8, null },
                    { 119, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 8, null },
                    { 120, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 8, null },
                    { 121, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 9, null },
                    { 122, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 9, null },
                    { 123, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 9, null },
                    { 124, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 9, null },
                    { 125, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 9, null },
                    { 126, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 9, null },
                    { 127, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 9, null },
                    { 128, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 9, null },
                    { 129, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 9, null },
                    { 130, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 9, null },
                    { 131, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 9, null },
                    { 132, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 9, null },
                    { 133, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 9, null },
                    { 134, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 9, null },
                    { 135, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 9, null },
                    { 136, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 10, null },
                    { 137, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 10, null },
                    { 138, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 10, null },
                    { 139, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 10, null },
                    { 140, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 10, null },
                    { 141, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 10, null },
                    { 142, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 10, null },
                    { 143, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 10, null },
                    { 144, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 10, null },
                    { 145, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 10, null },
                    { 146, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 10, null },
                    { 147, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 10, null },
                    { 148, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 10, 0, 0, 0), 10, null },
                    { 149, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 12, 0, 0, 0), 10, null },
                    { 150, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Available", new TimeSpan(0, 14, 0, 0, 0), 10, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "Ap_Id",
                keyValue: 150);

            migrationBuilder.AlterColumn<int>(
                name: "P_Id",
                table: "Appointments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "A_Status",
                table: "Appointments",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
