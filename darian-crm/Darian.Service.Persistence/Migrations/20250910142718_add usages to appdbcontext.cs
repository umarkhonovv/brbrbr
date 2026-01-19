using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addusagestoappdbcontext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usage_ClientRequests_ClientRequestId",
                table: "Usage");

            migrationBuilder.DropForeignKey(
                name: "FK_Usage_Users_CanceledById",
                table: "Usage");

            migrationBuilder.DropForeignKey(
                name: "FK_Usage_Users_CreatedById",
                table: "Usage");

            migrationBuilder.DropForeignKey(
                name: "FK_Usage_Users_ModifiedById",
                table: "Usage");

            migrationBuilder.DropForeignKey(
                name: "FK_Usage_Warehouses_WarehouseId",
                table: "Usage");

            migrationBuilder.DropForeignKey(
                name: "FK_UsageItem_Items_ItemId",
                table: "UsageItem");

            migrationBuilder.DropForeignKey(
                name: "FK_UsageItem_Usage_UsageId",
                table: "UsageItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsageItem",
                table: "UsageItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Usage",
                table: "Usage");

            migrationBuilder.DropIndex(
                name: "IX_Usage_WarehouseId",
                table: "Usage");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "Usage");

            migrationBuilder.RenameTable(
                name: "UsageItem",
                newName: "UsageItems");

            migrationBuilder.RenameTable(
                name: "Usage",
                newName: "Usages");

            migrationBuilder.RenameIndex(
                name: "IX_UsageItem_UsageId",
                table: "UsageItems",
                newName: "IX_UsageItems_UsageId");

            migrationBuilder.RenameIndex(
                name: "IX_UsageItem_ItemId",
                table: "UsageItems",
                newName: "IX_UsageItems_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_Usage_ModifiedById",
                table: "Usages",
                newName: "IX_Usages_ModifiedById");

            migrationBuilder.RenameIndex(
                name: "IX_Usage_CreatedById",
                table: "Usages",
                newName: "IX_Usages_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_Usage_ClientRequestId",
                table: "Usages",
                newName: "IX_Usages_ClientRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_Usage_CanceledById",
                table: "Usages",
                newName: "IX_Usages_CanceledById");

            migrationBuilder.AddColumn<int>(
                name: "WarehouseId",
                table: "UsageItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsageItems",
                table: "UsageItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Usages",
                table: "Usages",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 10, 14, 27, 15, 317, DateTimeKind.Unspecified).AddTicks(2250), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 10, 14, 27, 15, 317, DateTimeKind.Unspecified).AddTicks(2269), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 10, 14, 27, 15, 317, DateTimeKind.Unspecified).AddTicks(2271), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.CreateIndex(
                name: "IX_UsageItems_WarehouseId",
                table: "UsageItems",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_UsageItems_Items_ItemId",
                table: "UsageItems",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsageItems_Usages_UsageId",
                table: "UsageItems",
                column: "UsageId",
                principalTable: "Usages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsageItems_Warehouses_WarehouseId",
                table: "UsageItems",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usages_ClientRequests_ClientRequestId",
                table: "Usages",
                column: "ClientRequestId",
                principalTable: "ClientRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Usages_Users_CanceledById",
                table: "Usages",
                column: "CanceledById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usages_Users_CreatedById",
                table: "Usages",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usages_Users_ModifiedById",
                table: "Usages",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsageItems_Items_ItemId",
                table: "UsageItems");

            migrationBuilder.DropForeignKey(
                name: "FK_UsageItems_Usages_UsageId",
                table: "UsageItems");

            migrationBuilder.DropForeignKey(
                name: "FK_UsageItems_Warehouses_WarehouseId",
                table: "UsageItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Usages_ClientRequests_ClientRequestId",
                table: "Usages");

            migrationBuilder.DropForeignKey(
                name: "FK_Usages_Users_CanceledById",
                table: "Usages");

            migrationBuilder.DropForeignKey(
                name: "FK_Usages_Users_CreatedById",
                table: "Usages");

            migrationBuilder.DropForeignKey(
                name: "FK_Usages_Users_ModifiedById",
                table: "Usages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Usages",
                table: "Usages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsageItems",
                table: "UsageItems");

            migrationBuilder.DropIndex(
                name: "IX_UsageItems_WarehouseId",
                table: "UsageItems");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "UsageItems");

            migrationBuilder.RenameTable(
                name: "Usages",
                newName: "Usage");

            migrationBuilder.RenameTable(
                name: "UsageItems",
                newName: "UsageItem");

            migrationBuilder.RenameIndex(
                name: "IX_Usages_ModifiedById",
                table: "Usage",
                newName: "IX_Usage_ModifiedById");

            migrationBuilder.RenameIndex(
                name: "IX_Usages_CreatedById",
                table: "Usage",
                newName: "IX_Usage_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_Usages_ClientRequestId",
                table: "Usage",
                newName: "IX_Usage_ClientRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_Usages_CanceledById",
                table: "Usage",
                newName: "IX_Usage_CanceledById");

            migrationBuilder.RenameIndex(
                name: "IX_UsageItems_UsageId",
                table: "UsageItem",
                newName: "IX_UsageItem_UsageId");

            migrationBuilder.RenameIndex(
                name: "IX_UsageItems_ItemId",
                table: "UsageItem",
                newName: "IX_UsageItem_ItemId");

            migrationBuilder.AddColumn<int>(
                name: "WarehouseId",
                table: "Usage",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Usage",
                table: "Usage",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsageItem",
                table: "UsageItem",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 10, 8, 46, 47, 724, DateTimeKind.Unspecified).AddTicks(79), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 10, 8, 46, 47, 724, DateTimeKind.Unspecified).AddTicks(95), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 10, 8, 46, 47, 724, DateTimeKind.Unspecified).AddTicks(98), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.CreateIndex(
                name: "IX_Usage_WarehouseId",
                table: "Usage",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Usage_ClientRequests_ClientRequestId",
                table: "Usage",
                column: "ClientRequestId",
                principalTable: "ClientRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Usage_Users_CanceledById",
                table: "Usage",
                column: "CanceledById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usage_Users_CreatedById",
                table: "Usage",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usage_Users_ModifiedById",
                table: "Usage",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usage_Warehouses_WarehouseId",
                table: "Usage",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsageItem_Items_ItemId",
                table: "UsageItem",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UsageItem_Usage_UsageId",
                table: "UsageItem",
                column: "UsageId",
                principalTable: "Usage",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
