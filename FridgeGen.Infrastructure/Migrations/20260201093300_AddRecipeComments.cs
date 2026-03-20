using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeGen.Infrastructure.Migrations;

[Migration("20260201093300_AddRecipeComments")]
public partial class AddRecipeComments : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "RecipeComments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RecipeId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                ParentCommentId = table.Column<Guid>(type: "uuid", nullable: true),
                Text = table.Column<string>(type: "character varying(1500)", maxLength: 1500, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeComments", x => x.Id);
                table.ForeignKey(
                    name: "FK_RecipeComments_RecipeComments_ParentCommentId",
                    column: x => x.ParentCommentId,
                    principalTable: "RecipeComments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RecipeComments_Recipes_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: "Recipes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RecipeComments_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_RecipeComments_RecipeId_CreatedAt",
            table: "RecipeComments",
            columns: new[] { "RecipeId", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_RecipeComments_ParentCommentId_CreatedAt",
            table: "RecipeComments",
            columns: new[] { "ParentCommentId", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_RecipeComments_UserId",
            table: "RecipeComments",
            column: "UserId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "RecipeComments");
    }
}
