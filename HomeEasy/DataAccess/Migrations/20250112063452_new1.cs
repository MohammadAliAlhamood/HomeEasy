using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HomeEasy.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class new1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAvailable",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1025973e-50ec-4e34-ace3-706d6d772e32", "AQAAAAIAAYagAAAAEATeUfFe5LLxXNMYxlM6d2RELnAeKFvwi399AUlRjAghRWDidj66g3hQzW3Q57U79w==", "4e4163e3-3a6d-4d20-b5c9-9dc1362406ca" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "bbc622bf-5bc8-4e96-a683-f1fa201c5648", "AQAAAAIAAYagAAAAEOmGeteIM+1t8mK17TFrUsPtUNaqmAA27rQ00y7uZHvuSKmscNUlabcavuVSUUjypg==", "82c395b5-0819-489f-9696-200349e6169b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "70067492-6f9e-48fb-aa7e-45ad39a8a473", "AQAAAAIAAYagAAAAEHif6KyZvzGUoO6//4Va1fgGlydYmMA4ngEUFvBg8tSIJAMU4PCd2R+5i7C8hQBXOA==", "b71e47d3-9466-436e-a350-cbb261f64c7f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "064ce7a8-a068-44f0-a5ef-c21dca1367ef", "AQAAAAIAAYagAAAAEKMRC+ofjNgmr56WMxt3Aymrz860xPKGcGn3gAGuyujgw+mjidxlnU0yrexocWYvZA==", "8005dec4-b57d-457f-a9af-616dd439735a" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "ab249082-225f-4008-b4f1-25d6153c4a07", "AQAAAAIAAYagAAAAEElFtIzd1GkbUhfrhQICAyaiSKrtKb9kUt1mzv8UNRjDggx+7Kbjqw/IbgUI2TtZBA==", "8f395e8c-ec9b-4bf5-95c8-bdfab426b566" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8a7b616b-ead6-449a-90a4-4d80666faf63", "AQAAAAIAAYagAAAAEDDlaKbKBE2vF9I87mEqnkxtyZjwP+tBk9T5FaCfwiynW8Td+0sc+fJsnzicN9eZyg==", "b891a03d-d91f-4b34-9833-a46a74a53dda" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6afb51c4-1746-4fc2-a7f5-3ce1f327e9c0", "AQAAAAIAAYagAAAAED3iYbVEd7H70t6VYfB659VfFS0EIeas+3lcYOpALh2mMdls+0WG2UsxvJqXBH1YjQ==", "1899a0c6-3c01-4ef3-8a5f-ad39bcfb9793" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 4,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 5,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 6,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 7,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 8,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 9,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 10,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 11,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 12,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 13,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 14,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 15,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 16,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 17,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 18,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 19,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 20,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 21,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 22,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 23,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 24,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 25,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 26,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 27,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 28,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 29,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 30,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 31,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 32,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 33,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 34,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 35,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 36,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 37,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 38,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 39,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 40,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 41,
                column: "IsAvailable",
                value: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 42,
                column: "IsAvailable",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAvailable",
                table: "Services");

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

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d8b8c20f-2c8e-490c-b93a-f950792cda47", "AQAAAAIAAYagAAAAEP0PfCUTWaeQpIIL4Trj4uEjz4X//YEXcA5g6hThqnd//0+dYyfQzDkMPVx+8RC31Q==", "8d579df6-41dd-4908-b5f5-b6cbba732a8f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "4",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1c6fd1b3-d784-4756-ad6d-3c1c56951153", "AQAAAAIAAYagAAAAEFgf5PDL7HzddZsiBiT2+dwclNcnmStgDl3aT15ZPMk31hWZHAHrjpo8x8WF1UA1BQ==", "289d7b16-21bf-4279-8f0f-d02e68ea3a1f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "02a0f994-25a1-4928-be7e-3f1f0c03dba6", "AQAAAAIAAYagAAAAEHcE22812dNEvYWfVcpPuA8WVwJDLDau0usY6EEiqre+iGKZSIxJBZG7rCL8T/yg9Q==", "7633e403-1846-430d-8bb4-bbd8e6bdfac0" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d851c051-2ce9-4604-a1c0-c05cb9f9a3a1", "AQAAAAIAAYagAAAAEHIQRpOOnUqkLoHf97pJGS7vw9KdBjvzzceruwqAlQETc6p5kPTd4gEoaseWqUVEJg==", "f99622e3-b990-43e8-9684-a7fdb6182124" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "0001e3df-d5de-43e9-a0c3-607af58fc694", "AQAAAAIAAYagAAAAEOoHXRXQh7i9DwYaLxbdblcfBVYXraRvu6MrGzT0qWD+xcEtYm7doOHJHWl5tJctTQ==", "500cc5b6-eee3-4a56-a134-99b191587ba3" });
        }
    }
}
