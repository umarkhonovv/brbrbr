using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Darian.Service.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddedRequestDraftsMigrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TelegramId",
                table: "Clients",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RequestDraftStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestDraftStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientRequestDrafts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClientId = table.Column<int>(type: "integer", nullable: false),
                    ItemGroupId = table.Column<int>(type: "integer", nullable: true),
                    ItemBrandId = table.Column<int>(type: "integer", nullable: true),
                    ItemModel = table.Column<string>(type: "text", nullable: true),
                    CloseTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RequestDraftStatusId = table.Column<int>(type: "integer", nullable: false),
                    IsCanceled = table.Column<bool>(type: "boolean", nullable: false),
                    CanceledTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CanceledById = table.Column<int>(type: "integer", nullable: true),
                    CreatedTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedById = table.Column<int>(type: "integer", nullable: true),
                    ModifiedTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedById = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientRequestDrafts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientRequestDrafts_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientRequestDrafts_ItemBrands_ItemBrandId",
                        column: x => x.ItemBrandId,
                        principalTable: "ItemBrands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientRequestDrafts_ItemGroups_ItemGroupId",
                        column: x => x.ItemGroupId,
                        principalTable: "ItemGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientRequestDrafts_RequestDraftStatus_RequestDraftStatusId",
                        column: x => x.RequestDraftStatusId,
                        principalTable: "RequestDraftStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientRequestDrafts_Users_CanceledById",
                        column: x => x.CanceledById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientRequestDrafts_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientRequestDrafts_Users_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClientRequestDraftComments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Comment = table.Column<string>(type: "text", nullable: false),
                    PostTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ClientRequestDraftId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientRequestDraftComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientRequestDraftComments_ClientRequestDrafts_ClientReques~",
                        column: x => x.ClientRequestDraftId,
                        principalTable: "ClientRequestDrafts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientRequestDraftComments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "RequestDraftStatus",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Новый" },
                    { 2, "В процессе" },
                    { 3, "Создана заявка" },
                    { 4, "Закрыть" },
                    { 5, "Спам" }
                });

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 17, 10, 36, 5, 827, DateTimeKind.Unspecified).AddTicks(1029), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 17, 10, 36, 5, 827, DateTimeKind.Unspecified).AddTicks(1043), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 17, 10, 36, 5, 827, DateTimeKind.Unspecified).AddTicks(1045), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestDraftComments_ClientRequestDraftId",
                table: "ClientRequestDraftComments",
                column: "ClientRequestDraftId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestDraftComments_UserId",
                table: "ClientRequestDraftComments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestDrafts_CanceledById",
                table: "ClientRequestDrafts",
                column: "CanceledById");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestDrafts_ClientId",
                table: "ClientRequestDrafts",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestDrafts_CreatedById",
                table: "ClientRequestDrafts",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestDrafts_ItemBrandId",
                table: "ClientRequestDrafts",
                column: "ItemBrandId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestDrafts_ItemGroupId",
                table: "ClientRequestDrafts",
                column: "ItemGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestDrafts_ModifiedById",
                table: "ClientRequestDrafts",
                column: "ModifiedById");

            migrationBuilder.CreateIndex(
                name: "IX_ClientRequestDrafts_RequestDraftStatusId",
                table: "ClientRequestDrafts",
                column: "RequestDraftStatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientRequestDraftComments");

            migrationBuilder.DropTable(
                name: "ClientRequestDrafts");

            migrationBuilder.DropTable(
                name: "RequestDraftStatus");

            migrationBuilder.DropColumn(
                name: "TelegramId",
                table: "Clients");

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 14, 12, 38, 29, 627, DateTimeKind.Unspecified).AddTicks(4928), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 14, 12, 38, 29, 627, DateTimeKind.Unspecified).AddTicks(4947), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.UpdateData(
                table: "UserNotifications",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedTime",
                value: new DateTimeOffset(new DateTime(2025, 11, 14, 12, 38, 29, 627, DateTimeKind.Unspecified).AddTicks(4957), new TimeSpan(0, 0, 0, 0, 0)));
        }
    }
}
