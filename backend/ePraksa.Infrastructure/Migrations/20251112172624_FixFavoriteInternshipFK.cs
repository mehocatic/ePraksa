using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ePraksa.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixFavoriteInternshipFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_favorite_internship_internship_InternshipId1",
                table: "favorite_internship");

            migrationBuilder.DropIndex(
                name: "IX_favorite_internship_InternshipId1",
                table: "favorite_internship");

            migrationBuilder.DropColumn(
                name: "InternshipId1",
                table: "favorite_internship");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InternshipId1",
                table: "favorite_internship",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_favorite_internship_InternshipId1",
                table: "favorite_internship",
                column: "InternshipId1");

            migrationBuilder.AddForeignKey(
                name: "FK_favorite_internship_internship_InternshipId1",
                table: "favorite_internship",
                column: "InternshipId1",
                principalTable: "internship",
                principalColumn: "internship_id");
        }
    }
}
