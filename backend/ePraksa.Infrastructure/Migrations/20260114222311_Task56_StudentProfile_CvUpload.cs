using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ePraksa.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Task56_StudentProfile_CvUpload : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StudentProfileId",
                table: "student_technology",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CvFileName",
                table: "student_profile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CvFilePath",
                table: "student_profile",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_student_technology_StudentProfileId",
                table: "student_technology",
                column: "StudentProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_student_technology_student_profile_StudentProfileId",
                table: "student_technology",
                column: "StudentProfileId",
                principalTable: "student_profile",
                principalColumn: "profile_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_student_technology_student_profile_StudentProfileId",
                table: "student_technology");

            migrationBuilder.DropIndex(
                name: "IX_student_technology_StudentProfileId",
                table: "student_technology");

            migrationBuilder.DropColumn(
                name: "StudentProfileId",
                table: "student_technology");

            migrationBuilder.DropColumn(
                name: "CvFileName",
                table: "student_profile");

            migrationBuilder.DropColumn(
                name: "CvFilePath",
                table: "student_profile");
        }
    }
}
