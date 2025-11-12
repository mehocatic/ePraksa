using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ePraksa.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixes_shadowError : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_internship_technology_internship_InternshipId1",
                table: "internship_technology");

            migrationBuilder.DropForeignKey(
                name: "FK_internship_technology_technology_TechnologyId1",
                table: "internship_technology");

            migrationBuilder.DropForeignKey(
                name: "FK_review_student_internship_StudentInternshipId1",
                table: "review");

            migrationBuilder.DropForeignKey(
                name: "FK_student_internship_internship_InternshipId1",
                table: "student_internship");

            migrationBuilder.DropIndex(
                name: "IX_student_internship_InternshipId1",
                table: "student_internship");

            migrationBuilder.DropIndex(
                name: "IX_review_StudentInternshipId1",
                table: "review");

            migrationBuilder.DropIndex(
                name: "IX_internship_technology_InternshipId1",
                table: "internship_technology");

            migrationBuilder.DropIndex(
                name: "IX_internship_technology_TechnologyId1",
                table: "internship_technology");

            migrationBuilder.DropColumn(
                name: "InternshipId1",
                table: "student_internship");

            migrationBuilder.DropColumn(
                name: "StudentInternshipId1",
                table: "review");

            migrationBuilder.DropColumn(
                name: "InternshipId1",
                table: "internship_technology");

            migrationBuilder.DropColumn(
                name: "TechnologyId1",
                table: "internship_technology");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InternshipId1",
                table: "student_internship",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StudentInternshipId1",
                table: "review",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InternshipId1",
                table: "internship_technology",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TechnologyId1",
                table: "internship_technology",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_student_internship_InternshipId1",
                table: "student_internship",
                column: "InternshipId1");

            migrationBuilder.CreateIndex(
                name: "IX_review_StudentInternshipId1",
                table: "review",
                column: "StudentInternshipId1",
                unique: true,
                filter: "[StudentInternshipId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_internship_technology_InternshipId1",
                table: "internship_technology",
                column: "InternshipId1");

            migrationBuilder.CreateIndex(
                name: "IX_internship_technology_TechnologyId1",
                table: "internship_technology",
                column: "TechnologyId1");

            migrationBuilder.AddForeignKey(
                name: "FK_internship_technology_internship_InternshipId1",
                table: "internship_technology",
                column: "InternshipId1",
                principalTable: "internship",
                principalColumn: "internship_id");

            migrationBuilder.AddForeignKey(
                name: "FK_internship_technology_technology_TechnologyId1",
                table: "internship_technology",
                column: "TechnologyId1",
                principalTable: "technology",
                principalColumn: "technology_id");

            migrationBuilder.AddForeignKey(
                name: "FK_review_student_internship_StudentInternshipId1",
                table: "review",
                column: "StudentInternshipId1",
                principalTable: "student_internship",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_student_internship_internship_InternshipId1",
                table: "student_internship",
                column: "InternshipId1",
                principalTable: "internship",
                principalColumn: "internship_id");
        }
    }
}
