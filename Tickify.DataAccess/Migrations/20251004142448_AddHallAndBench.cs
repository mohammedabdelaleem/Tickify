using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tickify.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class AddHallAndBench : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Halls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CinemaId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdateddBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Halls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Halls_Cinemas_CinemaId",
                        column: x => x.CinemaId,
                        principalTable: "Cinemas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Benchs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<int>(type: "int", nullable: false),
                    NumberOfChairs = table.Column<int>(type: "int", nullable: false),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    PriceFactor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdateddBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Benchs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Benchs_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0197a123-d4f5-78ab-9cde-ffe7a9b01c23",
                column: "IsDefault",
                value: false);

            migrationBuilder.InsertData(
                table: "Halls",
                columns: new[] { "Id", "CinemaId", "CreatedBy", "CreatedDate", "Name", "UpdatedDate", "UpdateddBy" },
                values: new object[,]
                {
                    { 1, 1, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hall A", null, null },
                    { 2, 1, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hall B", null, null },
                    { 3, 2, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hall A", null, null },
                    { 4, 2, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hall B", null, null },
                    { 5, 2, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hall C", null, null }
                });

            migrationBuilder.InsertData(
                table: "Benchs",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "HallId", "Number", "NumberOfChairs", "PriceFactor", "UpdatedDate", "UpdateddBy" },
                values: new object[,]
                {
                    { 1, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 20, 1.20m, null, null },
                    { 2, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 20, 1.20m, null, null },
                    { 3, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, 20, 1.10m, null, null },
                    { 4, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 20, 1.10m, null, null },
                    { 5, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5, 20, 1.05m, null, null },
                    { 6, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 20, 1.05m, null, null },
                    { 7, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 7, 20, 1.05m, null, null },
                    { 8, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 8, 20, 1.00m, null, null },
                    { 9, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 9, 20, 1.00m, null, null },
                    { 10, "admin", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 10, 20, 1.00m, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Benchs_HallId",
                table: "Benchs",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_Halls_CinemaId",
                table: "Halls",
                column: "CinemaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Benchs");

            migrationBuilder.DropTable(
                name: "Halls");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0197a123-d4f5-78ab-9cde-ffe7a9b01c23",
                column: "IsDefault",
                value: true);
        }
    }
}
