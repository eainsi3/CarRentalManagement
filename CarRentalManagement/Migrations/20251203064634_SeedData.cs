using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Colour",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3288), new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3300), "Black", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3302), new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3302), "Blue", "System" }
                });

            migrationBuilder.InsertData(
                table: "Make",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3430), new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3431), "BMW", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3432), new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3433), "Toyota", "System" }
                });

            migrationBuilder.InsertData(
                table: "Model",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3481), new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3482), "i4", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3483), new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3483), "X5", "System" },
                    { 3, "System", new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3484), new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3485), "Prius", "System" },
                    { 4, "System", new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3486), new DateTime(2025, 12, 3, 14, 46, 33, 498, DateTimeKind.Local).AddTicks(3486), "C-HR", "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
