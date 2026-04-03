using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SchoolManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedExtendedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Classes",
                columns: new[] { "Id", "ClassCode", "ClassName", "SchoolId", "TeacherUserId" },
                values: new object[,]
                {
                    { 8, "8B-2026", "Class 8B", 1, 1 },
                    { 9, "9B-2026", "Class 9B", 1, 2 }
                });

            migrationBuilder.InsertData(
                table: "Schools",
                columns: new[] { "Id", "Address", "City", "Postcode", "SchoolName", "State" },
                values: new object[] { 3, "Kozhikode", "KZD", "673001", "Govt. HSS", "Kerala" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FirstName", "IsActive", "LastName", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { 9, "anita@test.com", "Anita", true, "Menon", "/3vZexp3id3Sd1Ei/WgX8xc2ctqfgCzuxX8oQyW/WJ8=", "Teacher" },
                    { 10, "vijay@test.com", "Vijay", true, "P", "sqH0/QpGBgazTIkT4pgdrI0uKD13irpYbEFu4mKb+lQ=", "Student" },
                    { 11, "priya@test.com", "Priya", true, "R", "sqH0/QpGBgazTIkT4pgdrI0uKD13irpYbEFu4mKb+lQ=", "Student" },
                    { 12, "kiran@test.com", "Kiran", true, "S", "sqH0/QpGBgazTIkT4pgdrI0uKD13irpYbEFu4mKb+lQ=", "Student" },
                    { 13, "divya@test.com", "Divya", true, "M", "sqH0/QpGBgazTIkT4pgdrI0uKD13irpYbEFu4mKb+lQ=", "Student" },
                    { 14, "aditya@test.com", "Aditya", true, "K", "sqH0/QpGBgazTIkT4pgdrI0uKD13irpYbEFu4mKb+lQ=", "Student" }
                });

            migrationBuilder.InsertData(
                table: "Classes",
                columns: new[] { "Id", "ClassCode", "ClassName", "SchoolId", "TeacherUserId" },
                values: new object[] { 7, "8A-2026", "Class 8A", 3, 4 });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "ClassId", "DateOfBirth", "Gender", "IsActive", "Points", "UserId" },
                values: new object[,]
                {
                    { 5, 2, new DateTime(2010, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Female", true, 12, 11 },
                    { 6, 3, new DateTime(2011, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", true, 18, 12 },
                    { 9, 1, new DateTime(2010, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", true, 8, 10 },
                    { 11, 8, new DateTime(2012, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Male", true, 0, 14 },
                    { 10, 7, new DateTime(2012, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Female", true, 25, 13 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Classes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Schools",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
