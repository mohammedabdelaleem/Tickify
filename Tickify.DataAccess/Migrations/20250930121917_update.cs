using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tickify.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbSalesInvoiceItems_TbItems",
                table: "SalesInvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_TbSalesInvoiceItems_TbSalesInvoices",
                table: "SalesInvoiceItems");

            migrationBuilder.AlterColumn<int>(
                name: "MovieId",
                table: "SalesInvoiceItems",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_TbSalesInvoiceItems_TbItems",
                table: "SalesInvoiceItems",
                column: "MovieId",
                principalTable: "Movies",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_TbSalesInvoiceItems_TbSalesInvoices",
                table: "SalesInvoiceItems",
                column: "InvoiceId",
                principalTable: "SalesInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbSalesInvoiceItems_TbItems",
                table: "SalesInvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_TbSalesInvoiceItems_TbSalesInvoices",
                table: "SalesInvoiceItems");

            migrationBuilder.AlterColumn<int>(
                name: "MovieId",
                table: "SalesInvoiceItems",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TbSalesInvoiceItems_TbItems",
                table: "SalesInvoiceItems",
                column: "MovieId",
                principalTable: "Movies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TbSalesInvoiceItems_TbSalesInvoices",
                table: "SalesInvoiceItems",
                column: "InvoiceId",
                principalTable: "SalesInvoices",
                principalColumn: "Id");
        }
    }
}
