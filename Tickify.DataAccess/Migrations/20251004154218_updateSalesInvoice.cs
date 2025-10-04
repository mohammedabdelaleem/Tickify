using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tickify.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class updateSalesInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BenchClass",
                table: "SalesInvoiceItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "FinalPrice",
                table: "SalesInvoiceItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PriceFactor",
                table: "SalesInvoiceItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BenchClass",
                table: "SalesInvoiceItems");

            migrationBuilder.DropColumn(
                name: "FinalPrice",
                table: "SalesInvoiceItems");

            migrationBuilder.DropColumn(
                name: "PriceFactor",
                table: "SalesInvoiceItems");
        }
    }
}
