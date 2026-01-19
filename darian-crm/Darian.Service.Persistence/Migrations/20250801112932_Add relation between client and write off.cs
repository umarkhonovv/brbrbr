using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Addrelationbetweenclientandwriteoff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClientId",
                table: "WriteOffs",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WriteOffs_ClientId",
                table: "WriteOffs",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_WriteOffs_Clients_ClientId",
                table: "WriteOffs",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WriteOffs_Clients_ClientId",
                table: "WriteOffs");

            migrationBuilder.DropIndex(
                name: "IX_WriteOffs_ClientId",
                table: "WriteOffs");

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "WriteOffs");
        }
    }
}
