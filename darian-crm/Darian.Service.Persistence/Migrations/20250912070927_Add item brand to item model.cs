using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Additembrandtoitemmodel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BrandId",
                table: "ItemModels",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 12, 7, 9, 26, 974, DateTimeKind.Unspecified).AddTicks(5958), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 12, 7, 9, 26, 974, DateTimeKind.Unspecified).AddTicks(5992), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 12, 7, 9, 26, 974, DateTimeKind.Unspecified).AddTicks(5994), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.CreateIndex(
                name: "IX_ItemModels_BrandId",
                table: "ItemModels",
                column: "BrandId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemModels_ItemBrands_BrandId",
                table: "ItemModels",
                column: "BrandId",
                principalTable: "ItemBrands",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemModels_ItemBrands_BrandId",
                table: "ItemModels");

            migrationBuilder.DropIndex(
                name: "IX_ItemModels_BrandId",
                table: "ItemModels");

            migrationBuilder.DropColumn(
                name: "BrandId",
                table: "ItemModels");

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 12, 6, 50, 51, 612, DateTimeKind.Unspecified).AddTicks(7124), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 12, 6, 50, 51, 612, DateTimeKind.Unspecified).AddTicks(7141), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 12, 6, 50, 51, 612, DateTimeKind.Unspecified).AddTicks(7143), new TimeSpan(0, 0, 0, 0, 0)));
        }
    }
}
