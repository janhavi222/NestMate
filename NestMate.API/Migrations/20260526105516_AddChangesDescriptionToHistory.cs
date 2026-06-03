using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NestMate.API.Migrations
{
    /// <inheritdoc />
    public partial class AddChangesDescriptionToHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangesDescription",
                table: "ExpenseHistories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChangesDescription",
                table: "ExpenseHistories");
        }
    }
}
