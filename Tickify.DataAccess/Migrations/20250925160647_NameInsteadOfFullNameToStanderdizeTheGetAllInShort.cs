using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tickify.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class NameInsteadOfFullNameToStanderdizeTheGetAllInShort : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Producers",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Actors",
                newName: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Producers",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Actors",
                newName: "FullName");
        }
    }
}
