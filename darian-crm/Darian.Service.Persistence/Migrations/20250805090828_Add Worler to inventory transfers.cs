using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWorlertoinventorytransfers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WorkerId",
                table: "InventoryTransfers",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransfers_WorkerId",
                table: "InventoryTransfers",
                column: "WorkerId");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryTransfers_Workers_WorkerId",
                table: "InventoryTransfers",
                column: "WorkerId",
                principalTable: "Workers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryTransfers_Workers_WorkerId",
                table: "InventoryTransfers");

            migrationBuilder.DropIndex(
                name: "IX_InventoryTransfers_WorkerId",
                table: "InventoryTransfers");

            migrationBuilder.DropColumn(
                name: "WorkerId",
                table: "InventoryTransfers");
        }
    }
}
