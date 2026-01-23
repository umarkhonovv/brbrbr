using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedRequestDraftForTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_ClientRequests_RequestId",
                table: "Tasks");

            migrationBuilder.AlterColumn<int>(
                name: "RequestId",
                table: "Tasks",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "RequestDraftId",
                table: "Tasks",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Tasks",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 12, 8, 3, 16, 15, 372, DateTimeKind.Unspecified).AddTicks(4380), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 12, 8, 3, 16, 15, 372, DateTimeKind.Unspecified).AddTicks(4396), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 12, 8, 3, 16, 15, 372, DateTimeKind.Unspecified).AddTicks(4398), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_RequestDraftId",
                table: "Tasks",
                column: "RequestDraftId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_ClientRequestDrafts_RequestDraftId",
                table: "Tasks",
                column: "RequestDraftId",
                principalTable: "ClientRequestDrafts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_ClientRequests_RequestId",
                table: "Tasks",
                column: "RequestId",
                principalTable: "ClientRequests",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_ClientRequestDrafts_RequestDraftId",
                table: "Tasks");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_ClientRequests_RequestId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_RequestDraftId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "RequestDraftId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Tasks");

            migrationBuilder.AlterColumn<int>(
                name: "RequestId",
                table: "Tasks",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 12, 4, 16, 55, 41, 411, DateTimeKind.Unspecified).AddTicks(7587), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 12, 4, 16, 55, 41, 411, DateTimeKind.Unspecified).AddTicks(7641), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 12, 4, 16, 55, 41, 411, DateTimeKind.Unspecified).AddTicks(7643), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_ClientRequests_RequestId",
                table: "Tasks",
                column: "RequestId",
                principalTable: "ClientRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
