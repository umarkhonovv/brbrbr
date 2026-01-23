using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedRequestDraftStatusDataMigrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RequestDraftStatus",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "G1 Ожидает запчасть");

            migrationBuilder.UpdateData(
                table: "RequestDraftStatus",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "G3 Ожидает запчасть");

            migrationBuilder.InsertData(
                table: "RequestDraftStatus",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 6, "Закрыть" },
                    { 7, "Спам" }
                });

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 17, 14, 53, 20, 769, DateTimeKind.Unspecified).AddTicks(7282), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 17, 14, 53, 20, 769, DateTimeKind.Unspecified).AddTicks(7300), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 17, 14, 53, 20, 769, DateTimeKind.Unspecified).AddTicks(7302), new TimeSpan(0, 0, 0, 0, 0)));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RequestDraftStatus",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "RequestDraftStatus",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.UpdateData(
                table: "RequestDraftStatus",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Закрыть");

            migrationBuilder.UpdateData(
                table: "RequestDraftStatus",
                keyColumn: "Id",
                keyValue: 5,
                column: "Name",
                value: "Спам");

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 17, 10, 36, 5, 827, DateTimeKind.Unspecified).AddTicks(1029), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 17, 10, 36, 5, 827, DateTimeKind.Unspecified).AddTicks(1043), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 17, 10, 36, 5, 827, DateTimeKind.Unspecified).AddTicks(1045), new TimeSpan(0, 0, 0, 0, 0)));
        }
    }
}
