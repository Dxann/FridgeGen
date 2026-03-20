using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeGen.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProposedIngredientsToRecipeIngredient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeIngredients_Products_ProductId",
                table: "RecipeIngredients");

            migrationBuilder.AlterColumn<Guid>(
                name: "ProductId",
                table: "RecipeIngredients",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "ProposedName",
                table: "RecipeIngredients",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProposedUnit",
                table: "RecipeIngredients",
                type: "text",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeIngredients_Products_ProductId",
                table: "RecipeIngredients",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeIngredients_Products_ProductId",
                table: "RecipeIngredients");

            migrationBuilder.DropColumn(
                name: "ProposedName",
                table: "RecipeIngredients");

            migrationBuilder.DropColumn(
                name: "ProposedUnit",
                table: "RecipeIngredients");

            migrationBuilder.AlterColumn<Guid>(
                name: "ProductId",
                table: "RecipeIngredients",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeIngredients_Products_ProductId",
                table: "RecipeIngredients",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
