using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Adddeviceid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeviceId",
                table: "UserNotifications",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedTime", "DeviceId" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 8, 8, 0, 43, 50, 892, DateTimeKind.Unspecified).AddTicks(9902), new TimeSpan(0, 0, 0, 0, 0)), "device-12345" });

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedTime", "DeviceId" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 8, 8, 0, 43, 50, 892, DateTimeKind.Unspecified).AddTicks(9920), new TimeSpan(0, 0, 0, 0, 0)), "device-67890" });

            migrationBuilder.InsertData(
                table: "UserNotifications",
                columns: new[] { "Id", "CanceledById", "CanceledTime", "Content", "CreatedById", "CreatedTime", "DeviceId", "IsCanceled", "IsRead", "MessageId", "ModifiedById", "ModifiedTime", "ReadAt", "Title" },
                values: new object[] { 3, null, null, "We will be undergoing maintenance on our servers from 2 AM to 4 AM UTC. Please plan accordingly.", null, new DateTimeOffset(new DateTime(2025, 8, 8, 0, 43, 50, 892, DateTimeKind.Unspecified).AddTicks(9922), new TimeSpan(0, 0, 0, 0, 0)), "device-54321", false, false, "3", null, null, null, "Maintenance Notification" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "DeviceId",
                table: "UserNotifications");

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 8, 7, 18, 30, 44, 715, DateTimeKind.Unspecified).AddTicks(7143), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 8, 7, 18, 30, 44, 715, DateTimeKind.Unspecified).AddTicks(7162), new TimeSpan(0, 0, 0, 0, 0)));
        }
    }
}
