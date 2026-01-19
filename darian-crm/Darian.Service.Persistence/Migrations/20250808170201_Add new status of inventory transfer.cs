using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Addnewstatusofinventorytransfer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NameRu",
                table: "InventoryTransferStatuses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameUz",
                table: "InventoryTransferStatuses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "InventoryTransferStatuses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameRu", "NameUz" },
                values: new object[] { "Запрошено", "So'rov yuborildi" });

            migrationBuilder.UpdateData(
                table: "InventoryTransferStatuses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameRu", "NameUz" },
                values: new object[] { "Одобрено", "Tasdiqlandi" });

            migrationBuilder.UpdateData(
                table: "InventoryTransferStatuses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameRu", "NameUz" },
                values: new object[] { "Отклонено", "Rad etildi" });

            migrationBuilder.InsertData(
                table: "InventoryTransferStatuses",
                columns: new[] { "Id", "Name", "NameRu", "NameUz" },
                values: new object[] { 4, "Pending", "В ожидании", "Kutilmoqda" });

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 8, 8, 17, 1, 58, 373, DateTimeKind.Unspecified).AddTicks(9620), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 8, 8, 17, 1, 58, 373, DateTimeKind.Unspecified).AddTicks(9637), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 8, 8, 17, 1, 58, 373, DateTimeKind.Unspecified).AddTicks(9639), new TimeSpan(0, 0, 0, 0, 0)));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "InventoryTransferStatuses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DropColumn(
                name: "NameRu",
                table: "InventoryTransferStatuses");

            migrationBuilder.DropColumn(
                name: "NameUz",
                table: "InventoryTransferStatuses");

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 8, 8, 0, 43, 50, 892, DateTimeKind.Unspecified).AddTicks(9902), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 8, 8, 0, 43, 50, 892, DateTimeKind.Unspecified).AddTicks(9920), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 8, 8, 0, 43, 50, 892, DateTimeKind.Unspecified).AddTicks(9922), new TimeSpan(0, 0, 0, 0, 0)));
        }
    }
}
