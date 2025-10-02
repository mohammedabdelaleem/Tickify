using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tickify.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class sync1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Discriminator", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[] { "0197a123-d4f5-78ab-9cde-ffe7a9b01c23", "0197a123-d4f5-78ab-9cde-ffe7b4c56f89", "ApplicationRole", true, false, "DeliveryMan", "DELIVERYMAN" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "IsDisabled", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "d21f47a9-6a5e-42c0-b6e1-3a9c5cb38e75", 0, "e54a2d93-b4f8-4d4d-a3f2-7b6b9a21c55e", "deliveryMan@tickify.com", true, "tickify deliveryMan", false, false, null, "DELIVERYMAN@TICKIFY.COM", "DELIVERYMAN@TICKIFY.COM", "AQAAAAIAAYagAAAAEJx8d7Lo1iQOgBqK1Z5wGxwNz+lmqjR8Ld7y5h8Z5Oq8jG6mwr8jG5aFdsK2OQF3JA==", null, false, "F3B9D8A46C5D47E0A2B1C9F5E6A7D8C2", false, "deliveryMan@tickify.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "0197a123-d4f5-78ab-9cde-ffe7a9b01c23", "d21f47a9-6a5e-42c0-b6e1-3a9c5cb38e75" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "0197a123-d4f5-78ab-9cde-ffe7a9b01c23", "d21f47a9-6a5e-42c0-b6e1-3a9c5cb38e75" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0197a123-d4f5-78ab-9cde-ffe7a9b01c23");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d21f47a9-6a5e-42c0-b6e1-3a9c5cb38e75");
        }
    }
}
