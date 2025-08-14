using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HomeEasy.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class data4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c19ac2a2-5256-4ec6-9569-2f16fe1c9639", "AQAAAAIAAYagAAAAEMhE/vWI0qGHs+X6eB89xuvAqmmRxbBxxe4TPDxU/QiCzHf91fQLbIKHqjn/VFLMww==", "8db2c293-dc2d-4084-88f7-2098e73d0b66" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f179289c-e393-421a-8a73-b5064b948fa4", "AQAAAAIAAYagAAAAEFl1Z+GiCwCU/5FDsRhQLK10gkom3FucdSmK+0j+vqTOdRQiWrNGpk+7ZNUxpKhtfw==", "8ca61826-9888-44c4-89b4-baace1a5eef9" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "City", "ConcurrencyStamp", "Discriminator", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "Name", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "PostalCode", "Role", "SecurityStamp", "State", "StreetAddress", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "3", 0, null, "d8b8c20f-2c8e-490c-b93a-f950792cda47", "ApplicationUser", "employee1@example.com", true, false, null, "Employee One", "EMPLOYEE1@EXAMPLE.COM", "EMPLOYEE1@EXAMPLE.COM", "AQAAAAIAAYagAAAAEP0PfCUTWaeQpIIL4Trj4uEjz4X//YEXcA5g6hThqnd//0+dYyfQzDkMPVx+8RC31Q==", null, false, null, "Employee", "8d579df6-41dd-4908-b5f5-b6cbba732a8f", null, null, false, "employee1@example.com" },
                    { "4", 0, null, "1c6fd1b3-d784-4756-ad6d-3c1c56951153", "ApplicationUser", "employee2@example.com", true, false, null, "Employee Two", "EMPLOYEE2@EXAMPLE.COM", "EMPLOYEE2@EXAMPLE.COM", "AQAAAAIAAYagAAAAEFgf5PDL7HzddZsiBiT2+dwclNcnmStgDl3aT15ZPMk31hWZHAHrjpo8x8WF1UA1BQ==", null, false, null, "Employee", "289d7b16-21bf-4279-8f0f-d02e68ea3a1f", null, null, false, "employee2@example.com" },
                    { "5", 0, null, "02a0f994-25a1-4928-be7e-3f1f0c03dba6", "ApplicationUser", "employee3@example.com", true, false, null, "Employee Three", "EMPLOYEE3@EXAMPLE.COM", "EMPLOYEE3@EXAMPLE.COM", "AQAAAAIAAYagAAAAEHcE22812dNEvYWfVcpPuA8WVwJDLDau0usY6EEiqre+iGKZSIxJBZG7rCL8T/yg9Q==", null, false, null, "Employee", "7633e403-1846-430d-8bb4-bbd8e6bdfac0", null, null, false, "employee3@example.com" },
                    { "6", 0, null, "d851c051-2ce9-4604-a1c0-c05cb9f9a3a1", "ApplicationUser", "employee4@example.com", true, false, null, "Employee Four", "EMPLOYEE4@EXAMPLE.COM", "EMPLOYEE4@EXAMPLE.COM", "AQAAAAIAAYagAAAAEHIQRpOOnUqkLoHf97pJGS7vw9KdBjvzzceruwqAlQETc6p5kPTd4gEoaseWqUVEJg==", null, false, null, "Employee", "f99622e3-b990-43e8-9684-a7fdb6182124", null, null, false, "employee4@example.com" },
                    { "7", 0, null, "0001e3df-d5de-43e9-a0c3-607af58fc694", "ApplicationUser", "employee5@example.com", true, false, null, "Employee Five", "EMPLOYEE5@EXAMPLE.COM", "EMPLOYEE5@EXAMPLE.COM", "AQAAAAIAAYagAAAAEOoHXRXQh7i9DwYaLxbdblcfBVYXraRvu6MrGzT0qWD+xcEtYm7doOHJHWl5tJctTQ==", null, false, null, "Employee", "500cc5b6-eee3-4a56-a134-99b191587ba3", null, null, false, "employee5@example.com" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "CategoryId", "Description", "Price", "ProviderId", "Title" },
                values: new object[,]
                {
                    { 3, 2, "Description for Service 1 by Employee 1", 60.0, "3", "Service 1 by Employee 1" },
                    { 4, 3, "Description for Service 2 by Employee 1", 70.0, "3", "Service 2 by Employee 1" },
                    { 5, 1, "Description for Service 3 by Employee 1", 80.0, "3", "Service 3 by Employee 1" },
                    { 6, 2, "Description for Service 4 by Employee 1", 90.0, "3", "Service 4 by Employee 1" },
                    { 7, 3, "Description for Service 5 by Employee 1", 100.0, "3", "Service 5 by Employee 1" },
                    { 8, 1, "Description for Service 6 by Employee 1", 110.0, "3", "Service 6 by Employee 1" },
                    { 9, 2, "Description for Service 7 by Employee 1", 120.0, "3", "Service 7 by Employee 1" },
                    { 10, 3, "Description for Service 8 by Employee 1", 130.0, "3", "Service 8 by Employee 1" },
                    { 11, 2, "Description for Service 1 by Employee 2", 60.0, "4", "Service 1 by Employee 2" },
                    { 12, 3, "Description for Service 2 by Employee 2", 70.0, "4", "Service 2 by Employee 2" },
                    { 13, 1, "Description for Service 3 by Employee 2", 80.0, "4", "Service 3 by Employee 2" },
                    { 14, 2, "Description for Service 4 by Employee 2", 90.0, "4", "Service 4 by Employee 2" },
                    { 15, 3, "Description for Service 5 by Employee 2", 100.0, "4", "Service 5 by Employee 2" },
                    { 16, 1, "Description for Service 6 by Employee 2", 110.0, "4", "Service 6 by Employee 2" },
                    { 17, 2, "Description for Service 7 by Employee 2", 120.0, "4", "Service 7 by Employee 2" },
                    { 18, 3, "Description for Service 8 by Employee 2", 130.0, "4", "Service 8 by Employee 2" },
                    { 19, 2, "Description for Service 1 by Employee 3", 60.0, "5", "Service 1 by Employee 3" },
                    { 20, 3, "Description for Service 2 by Employee 3", 70.0, "5", "Service 2 by Employee 3" },
                    { 21, 1, "Description for Service 3 by Employee 3", 80.0, "5", "Service 3 by Employee 3" },
                    { 22, 2, "Description for Service 4 by Employee 3", 90.0, "5", "Service 4 by Employee 3" },
                    { 23, 3, "Description for Service 5 by Employee 3", 100.0, "5", "Service 5 by Employee 3" },
                    { 24, 1, "Description for Service 6 by Employee 3", 110.0, "5", "Service 6 by Employee 3" },
                    { 25, 2, "Description for Service 7 by Employee 3", 120.0, "5", "Service 7 by Employee 3" },
                    { 26, 3, "Description for Service 8 by Employee 3", 130.0, "5", "Service 8 by Employee 3" },
                    { 27, 2, "Description for Service 1 by Employee 4", 60.0, "6", "Service 1 by Employee 4" },
                    { 28, 3, "Description for Service 2 by Employee 4", 70.0, "6", "Service 2 by Employee 4" },
                    { 29, 1, "Description for Service 3 by Employee 4", 80.0, "6", "Service 3 by Employee 4" },
                    { 30, 2, "Description for Service 4 by Employee 4", 90.0, "6", "Service 4 by Employee 4" },
                    { 31, 3, "Description for Service 5 by Employee 4", 100.0, "6", "Service 5 by Employee 4" },
                    { 32, 1, "Description for Service 6 by Employee 4", 110.0, "6", "Service 6 by Employee 4" },
                    { 33, 2, "Description for Service 7 by Employee 4", 120.0, "6", "Service 7 by Employee 4" },
                    { 34, 3, "Description for Service 8 by Employee 4", 130.0, "6", "Service 8 by Employee 4" },
                    { 35, 2, "Description for Service 1 by Employee 5", 60.0, "7", "Service 1 by Employee 5" },
                    { 36, 3, "Description for Service 2 by Employee 5", 70.0, "7", "Service 2 by Employee 5" },
                    { 37, 1, "Description for Service 3 by Employee 5", 80.0, "7", "Service 3 by Employee 5" },
                    { 38, 2, "Description for Service 4 by Employee 5", 90.0, "7", "Service 4 by Employee 5" },
                    { 39, 3, "Description for Service 5 by Employee 5", 100.0, "7", "Service 5 by Employee 5" },
                    { 40, 1, "Description for Service 6 by Employee 5", 110.0, "7", "Service 6 by Employee 5" },
                    { 41, 2, "Description for Service 7 by Employee 5", 120.0, "7", "Service 7 by Employee 5" },
                    { 42, 3, "Description for Service 8 by Employee 5", 130.0, "7", "Service 8 by Employee 5" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "208fded2-f59a-4ef7-bf4d-1af0d9fc6e85", "AQAAAAIAAYagAAAAEILQ12FZ60oEmw3H3fIi926e4i2LJ7d4v9k+iL/RsUd2OPKC8gb7gF/wb3GYOJeU8Q==", "c091cef0-a411-4f53-8411-9e5b64d71bd9" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "bd27f7a4-dd32-4935-836d-8bdc3bd5af42", "AQAAAAIAAYagAAAAEDjuZjbX8pQzuSsgbptezwybn+cbkk9XfaYwRQ/4UoGr0bDj6tHyU9IJSqgYa2rXSQ==", "11c04dd4-dddf-472d-893f-50d4379dfe6a" });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "CategoryId", "Description", "Price", "ProviderId", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Comprehensive cleaning for your home.", 100.0, "1", "Basic Home Cleaning" },
                    { 2, 2, "Repair and maintenance of home plumbing.", 150.0, "1", "Pipe Fixing" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "ApplicationUserId", "BookingDate", "CustomerId", "ServiceDate", "ServiceId", "Status" },
                values: new object[] { 1, null, new DateTime(2025, 1, 11, 12, 52, 27, 395, DateTimeKind.Local).AddTicks(7336), "2", new DateTime(2025, 1, 14, 12, 52, 27, 395, DateTimeKind.Local).AddTicks(7350), 1, "Pending" });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "ApplicationUserId", "Comment", "Rating", "ReviewDate", "ServiceId", "ServiceId1", "UserId" },
                values: new object[] { 1, null, "Excellent service!", 5, new DateTime(2025, 1, 11, 12, 52, 27, 395, DateTimeKind.Local).AddTicks(7400), 1, null, "2" });
        }
    }
}
