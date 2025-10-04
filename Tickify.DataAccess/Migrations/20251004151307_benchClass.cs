using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tickify.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class benchClass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 2,
                column: "BenchClass",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 3,
                column: "BenchClass",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 4,
                column: "BenchClass",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 5,
                column: "BenchClass",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 6,
                column: "BenchClass",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 7,
                column: "BenchClass",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 8,
                column: "BenchClass",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 9,
                column: "BenchClass",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 10,
                column: "BenchClass",
                value: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 2,
                column: "BenchClass",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 3,
                column: "BenchClass",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 4,
                column: "BenchClass",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 5,
                column: "BenchClass",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 6,
                column: "BenchClass",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 7,
                column: "BenchClass",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 8,
                column: "BenchClass",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 9,
                column: "BenchClass",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 10,
                column: "BenchClass",
                value: 10);
        }
    }
}
