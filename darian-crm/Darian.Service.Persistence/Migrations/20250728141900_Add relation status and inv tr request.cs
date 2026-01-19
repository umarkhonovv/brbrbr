using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Addrelationstatusandinvtrrequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryTransfers_InventoryTransferStatuses_StatusId",
                table: "InventoryTransfers");

            migrationBuilder.InsertData(
                table: "InventoryTransferStatuses",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Requested" },
                    { 2, "Approved" },
                    { 3, "Rejected" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryTransfers_InventoryTransferStatuses_StatusId",
                table: "InventoryTransfers",
                column: "StatusId",
                principalTable: "InventoryTransferStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryTransfers_InventoryTransferStatuses_StatusId",
                table: "InventoryTransfers");

            migrationBuilder.DeleteData(
                table: "InventoryTransferStatuses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "InventoryTransferStatuses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "InventoryTransferStatuses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryTransfers_InventoryTransferStatuses_StatusId",
                table: "InventoryTransfers",
                column: "StatusId",
                principalTable: "InventoryTransferStatuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
