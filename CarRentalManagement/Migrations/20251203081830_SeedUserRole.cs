using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ad2bcf0c-20db-474f-8407-5a6b159518ba", null, "Administrator", "ADMINISTRATOR" },
                    { "bd2bcf0c-20db-474f-8407-5a6b159518bb", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "3781efa7-66dc-47f0-860f-e506d04102e4", 0, "853f29ac-09f4-413c-bc3c-b8aaa04e0072", "admin@localhost.com", true, "Admin", "User", false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEL2aW6OsGF5n4aJgXDviFsm8PVfRuNi94xvPqgW8QmnUiq5AOFRkA8jk2pZhY7hyxg==", null, false, "51860c72-b8a4-480b-84a7-336db4825f3c", false, "admin@localhost.com" });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(489), new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(500) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(502), new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(502) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(632), new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(633) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(634), new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(635) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(695), new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(696) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(697), new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(697) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(698), new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(699) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(700), new DateTime(2025, 12, 3, 16, 18, 30, 303, DateTimeKind.Local).AddTicks(700) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bd2bcf0c-20db-474f-8407-5a6b159518bb");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ad2bcf0c-20db-474f-8407-5a6b159518ba");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3781efa7-66dc-47f0-860f-e506d04102e4");

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(2940), new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(2952) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(2954), new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(2954) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3142), new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3143) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3144), new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3144) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3201), new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3202) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3203), new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3204) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3205), new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3205) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3207), new DateTime(2025, 12, 3, 16, 12, 23, 41, DateTimeKind.Local).AddTicks(3207) });
        }
    }
}
