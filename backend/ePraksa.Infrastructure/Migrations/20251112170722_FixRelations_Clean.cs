using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ePraksa.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixRelations_Clean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InternshipTechnologyId",
                table: "internship_technology",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TechnologyId1",
                table: "internship_technology",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_internship_technology_InternshipTechnologyId",
                table: "internship_technology",
                column: "InternshipTechnologyId");

            migrationBuilder.CreateIndex(
                name: "IX_internship_technology_TechnologyId1",
                table: "internship_technology",
                column: "TechnologyId1");

            migrationBuilder.AddForeignKey(
                name: "FK_internship_technology_internship_technology_InternshipTechnologyId",
                table: "internship_technology",
                column: "InternshipTechnologyId",
                principalTable: "internship_technology",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_internship_technology_technology_TechnologyId1",
                table: "internship_technology",
                column: "TechnologyId1",
                principalTable: "technology",
                principalColumn: "technology_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_internship_technology_internship_technology_InternshipTechnologyId",
                table: "internship_technology");

            migrationBuilder.DropForeignKey(
                name: "FK_internship_technology_technology_TechnologyId1",
                table: "internship_technology");

            migrationBuilder.DropIndex(
                name: "IX_internship_technology_InternshipTechnologyId",
                table: "internship_technology");

            migrationBuilder.DropIndex(
                name: "IX_internship_technology_TechnologyId1",
                table: "internship_technology");

            migrationBuilder.DropColumn(
                name: "InternshipTechnologyId",
                table: "internship_technology");

            migrationBuilder.DropColumn(
                name: "TechnologyId1",
                table: "internship_technology");
        }
    }
}
