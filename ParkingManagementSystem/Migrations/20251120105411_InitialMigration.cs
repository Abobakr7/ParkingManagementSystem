using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ParkingManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sites",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Lat = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    Long = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sites", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tariffs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FirstHour = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    AdditionalHour = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    SiteId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tariffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tariffs_sites_SiteId",
                        column: x => x.SiteId,
                        principalTable: "sites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tickets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PlateNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    From = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    To = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    IsExtend = table.Column<bool>(type: "boolean", nullable: false),
                    SiteId = table.Column<Guid>(type: "uuid", nullable: false),
                    TariffId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tickets_sites_SiteId",
                        column: x => x.SiteId,
                        principalTable: "sites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_tariffs_TariffId",
                        column: x => x.TariffId,
                        principalTable: "tariffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "sites",
                columns: new[] { "Id", "Lat", "Long", "Name" },
                values: new object[,]
                {
                    { new Guid("4f0c3b03-2b0b-4a13-b4f2-3aa5e66d0c42"), "51.5074 N", "0.1278 W", "Site B" },
                    { new Guid("7c8d24cf-0f3c-4d3f-8014-0b44b0cbbc43"), "40.7128 N", "74.0060 W", "Site A" },
                    { new Guid("d4abe2d6-6f94-404d-9903-9da47adf7b35"), "51.5074 N", "0.1278 W", "Site C" }
                });

            migrationBuilder.InsertData(
                table: "tariffs",
                columns: new[] { "Id", "AdditionalHour", "FirstHour", "SiteId" },
                values: new object[,]
                {
                    { new Guid("4f0c3b03-9b0b-4a13-b4f2-3aa5e66d0c42"), 3.00m, 5.00m, new Guid("7c8d24cf-0f3c-4d3f-8014-0b44b0cbbc43") },
                    { new Guid("8f0c3b03-9b0b-4a13-b4f2-3aa5e66d0c42"), 4.00m, 6.00m, new Guid("4f0c3b03-2b0b-4a13-b4f2-3aa5e66d0c42") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tariffs_SiteId",
                table: "tariffs",
                column: "SiteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tickets_SiteId",
                table: "tickets",
                column: "SiteId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_TariffId",
                table: "tickets",
                column: "TariffId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tickets");

            migrationBuilder.DropTable(
                name: "tariffs");

            migrationBuilder.DropTable(
                name: "sites");
        }
    }
}
