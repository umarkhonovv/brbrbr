using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBatchnumbertoItemWarehouse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BatchNumber",
                table: "ItemWarehouses",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BatchNumber",
                table: "ItemWarehouses");
        }
    }
}
