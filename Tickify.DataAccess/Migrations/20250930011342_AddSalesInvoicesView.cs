using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tickify.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesInvoicesView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<string>(
                name: "DelivryManId",
                table: "SalesInvoices",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_DelivryManId",
                table: "SalesInvoices",
                column: "DelivryManId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_AspNetUsers_DelivryManId",
                table: "SalesInvoices",
                column: "DelivryManId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

			migrationBuilder.Sql(@"
            CREATE VIEW VwSalesInvoices AS
            SELECT 
                si.Id AS InvoiceId,
                u.FullName AS Name,
                si.InvoiceDate,
                si.DelivryDate,
                si.DelivryManId,
                si.OrderStatus,
                si.UserId,
                si.Phone,
                si.Address,
                si.City,
                u.Email,
                si.Notes,
                si.TrackingNumber,
                si.PaymentDate,
                si.PaymentIntentId,
                si.PaymentStatus,
                si.SessionId,
                si.Total
            FROM dbo.SalesInvoices si
            INNER JOIN dbo.AspNetUsers u ON si.UserId = u.Id
        ");
		}

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_AspNetUsers_DelivryManId",
                table: "SalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoices_DelivryManId",
                table: "SalesInvoices");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01978f6e-267c-7c96-b179-d2e08d73f69b");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c");

            migrationBuilder.AlterColumn<string>(
                name: "DelivryManId",
                table: "SalesInvoices",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "AspNetUsers",
                type: "nvarchar(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Discriminator", "Email", "EmailConfirmed", "FullName", "IsDisabled", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "01978f6e-267c-7c96-b179-d2e08d73f69b", 0, "01078f6e-267c-7c96-b179-d2e127b3bb2c", "ApplicationUser", "admin@tickify.com", true, "tickify admin", false, false, null, "ADMIN@TICKIFY.COM", "ADMIN@TICKIFY.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", null, false, "35744942C16C49B9B2300A03094FAF85", false, "admin@tickify.com" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c", 0, "b63b1db4-7a34-4c1a-93c1-83f312cd12d7", "ApplicationUser", "user@tickify.com", true, "tickify user", false, false, null, "USER@TICKIFY.COM", "USER@TICKIFY.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", null, false, "A92F1E67F4514B47B2A2C0D384C92A7D", false, "user@tickify.com" }
                });

			migrationBuilder.Sql("DROP VIEW IF EXISTS VwSalesInvoices");

		}
	}
}
