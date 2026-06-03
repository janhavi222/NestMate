using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NestMate.API.Migrations
{
    /// <inheritdoc />
    public partial class AddExpenseHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ModifiedByUserId",
                table: "Expenses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Expenses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ExpenseHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpenseId = table.Column<int>(type: "int", nullable: false),
                    PreviousAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PreviousCategory = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PreviousDescription = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ModifiedByUserId = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpenseHistories_Expenses_ExpenseId",
                        column: x => x.ExpenseId,
                        principalTable: "Expenses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExpenseHistories_Users_ModifiedByUserId",
                        column: x => x.ModifiedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_ModifiedByUserId",
                table: "Expenses",
                column: "ModifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseHistories_ExpenseId",
                table: "ExpenseHistories",
                column: "ExpenseId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseHistories_ModifiedByUserId",
                table: "ExpenseHistories",
                column: "ModifiedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Users_ModifiedByUserId",
                table: "Expenses",
                column: "ModifiedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Users_ModifiedByUserId",
                table: "Expenses");

            migrationBuilder.DropTable(
                name: "ExpenseHistories");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_ModifiedByUserId",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "ModifiedByUserId",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Expenses");
        }
    }
}
