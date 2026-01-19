using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InstallmentAppDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installment_Clients_ClientId",
                table: "Installment");

            migrationBuilder.DropForeignKey(
                name: "FK_Installment_Items_ItemId",
                table: "Installment");

            migrationBuilder.DropForeignKey(
                name: "FK_Installment_Users_CanceledById",
                table: "Installment");

            migrationBuilder.DropForeignKey(
                name: "FK_Installment_Users_CreatedById",
                table: "Installment");

            migrationBuilder.DropForeignKey(
                name: "FK_Installment_Users_ModifiedById",
                table: "Installment");

            migrationBuilder.DropForeignKey(
                name: "FK_Installment_Users_UserId",
                table: "Installment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Installment",
                table: "Installment");

            migrationBuilder.RenameTable(
                name: "Installment",
                newName: "Installments");

            migrationBuilder.RenameIndex(
                name: "IX_Installment_UserId",
                table: "Installments",
                newName: "IX_Installments_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Installment_ModifiedById",
                table: "Installments",
                newName: "IX_Installments_ModifiedById");

            migrationBuilder.RenameIndex(
                name: "IX_Installment_ItemId",
                table: "Installments",
                newName: "IX_Installments_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_Installment_CreatedById",
                table: "Installments",
                newName: "IX_Installments_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_Installment_ClientId",
                table: "Installments",
                newName: "IX_Installments_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_Installment_CanceledById",
                table: "Installments",
                newName: "IX_Installments_CanceledById");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Installments",
                table: "Installments",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 8, 13, 54, 4, 76, DateTimeKind.Unspecified).AddTicks(3127), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 8, 13, 54, 4, 76, DateTimeKind.Unspecified).AddTicks(3145), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 8, 13, 54, 4, 76, DateTimeKind.Unspecified).AddTicks(3147), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_Clients_ClientId",
                table: "Installments",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_Items_ItemId",
                table: "Installments",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_Users_CanceledById",
                table: "Installments",
                column: "CanceledById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_Users_CreatedById",
                table: "Installments",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_Users_ModifiedById",
                table: "Installments",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installments_Users_UserId",
                table: "Installments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installments_Clients_ClientId",
                table: "Installments");

            migrationBuilder.DropForeignKey(
                name: "FK_Installments_Items_ItemId",
                table: "Installments");

            migrationBuilder.DropForeignKey(
                name: "FK_Installments_Users_CanceledById",
                table: "Installments");

            migrationBuilder.DropForeignKey(
                name: "FK_Installments_Users_CreatedById",
                table: "Installments");

            migrationBuilder.DropForeignKey(
                name: "FK_Installments_Users_ModifiedById",
                table: "Installments");

            migrationBuilder.DropForeignKey(
                name: "FK_Installments_Users_UserId",
                table: "Installments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Installments",
                table: "Installments");

            migrationBuilder.RenameTable(
                name: "Installments",
                newName: "Installment");

            migrationBuilder.RenameIndex(
                name: "IX_Installments_UserId",
                table: "Installment",
                newName: "IX_Installment_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Installments_ModifiedById",
                table: "Installment",
                newName: "IX_Installment_ModifiedById");

            migrationBuilder.RenameIndex(
                name: "IX_Installments_ItemId",
                table: "Installment",
                newName: "IX_Installment_ItemId");

            migrationBuilder.RenameIndex(
                name: "IX_Installments_CreatedById",
                table: "Installment",
                newName: "IX_Installment_CreatedById");

            migrationBuilder.RenameIndex(
                name: "IX_Installments_ClientId",
                table: "Installment",
                newName: "IX_Installment_ClientId");

            migrationBuilder.RenameIndex(
                name: "IX_Installments_CanceledById",
                table: "Installment",
                newName: "IX_Installment_CanceledById");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Installment",
                table: "Installment",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 8, 13, 41, 8, 246, DateTimeKind.Unspecified).AddTicks(7339), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 8, 13, 41, 8, 246, DateTimeKind.Unspecified).AddTicks(7356), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 9, 8, 13, 41, 8, 246, DateTimeKind.Unspecified).AddTicks(7357), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddForeignKey(
                name: "FK_Installment_Clients_ClientId",
                table: "Installment",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installment_Items_ItemId",
                table: "Installment",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installment_Users_CanceledById",
                table: "Installment",
                column: "CanceledById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installment_Users_CreatedById",
                table: "Installment",
                column: "CreatedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installment_Users_ModifiedById",
                table: "Installment",
                column: "ModifiedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installment_Users_UserId",
                table: "Installment",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
