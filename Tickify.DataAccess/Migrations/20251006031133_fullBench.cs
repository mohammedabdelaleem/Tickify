using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tickify.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class fullBench : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFull",
                table: "Benchs");

            migrationBuilder.RenameColumn(
                name: "NumberOfChairs",
                table: "Benchs",
                newName: "TotalChairs");

            migrationBuilder.AddColumn<int>(
                name: "BookChairs",
                table: "Benchs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 1,
                column: "BookChairs",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 2,
                column: "BookChairs",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 3,
                column: "BookChairs",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 4,
                column: "BookChairs",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 5,
                column: "BookChairs",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 6,
                column: "BookChairs",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 7,
                column: "BookChairs",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 8,
                column: "BookChairs",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 9,
                column: "BookChairs",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Benchs",
                keyColumn: "Id",
                keyValue: 10,
                column: "BookChairs",
                value: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookChairs",
                table: "Benchs");

            migrationBuilder.RenameColumn(
                name: "TotalChairs",
                table: "Benchs",
                newName: "NumberOfChairs");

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
    }
}
