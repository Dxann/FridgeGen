using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FridgeGen.Infrastructure.Migrations;

[Migration("20260201094000_AddRecipeCommentLikes")]
public partial class AddRecipeCommentLikes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "RecipeCommentLikes",
            columns: table => new
            {
                CommentId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeCommentLikes", x => new { x.CommentId, x.UserId });
                table.ForeignKey(
                    name: "FK_RecipeCommentLikes_RecipeComments_CommentId",
                    column: x => x.CommentId,
                    principalTable: "RecipeComments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RecipeCommentLikes_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_RecipeCommentLikes_UserId",
            table: "RecipeCommentLikes",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_RecipeCommentLikes_CommentId_CreatedAt",
            table: "RecipeCommentLikes",
            columns: new[] { "CommentId", "CreatedAt" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "RecipeCommentLikes");
    }
}
