using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tickify.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class renameAndAppenColumnsForBench : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Number",
                table: "Benchs",
                newName: "BenchClass");

            migrationBuilder.AddColumn<bool>(
                name: "IsFull",
                table: "Benchs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 1,
                column: "IsFull",
                value: false);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 2,
                column: "IsFull",
                value: false);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 3,
                column: "IsFull",
                value: false);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 4,
                column: "IsFull",
                value: false);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 5,
                column: "IsFull",
                value: false);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 6,
                column: "IsFull",
                value: false);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 7,
                column: "IsFull",
                value: false);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 8,
                column: "IsFull",
                value: false);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 9,
                column: "IsFull",
                value: false);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 10,
                column: "IsFull",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFull",
                table: "Benchs");

            migrationBuilder.RenameColumn(
                name: "BenchClass",
                table: "Benchs",
                newName: "Number");
        }
    }
}
