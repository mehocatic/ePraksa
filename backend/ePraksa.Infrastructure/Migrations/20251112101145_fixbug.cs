using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ePraksa.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixbug : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "application_status",
                columns: table => new
                {
                    status_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_application_status", x => x.status_id);
                });

            migrationBuilder.CreateTable(
                name: "city",
                columns: table => new
                {
                    city_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_city", x => x.city_id);
                });

            migrationBuilder.CreateTable(
                name: "technology",
                columns: table => new
                {
                    technology_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_technology", x => x.technology_id);
                });

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    user_type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    registration_date = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderId = table.Column<int>(type: "int", nullable: false),
                    ReceiverId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    SentDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatMessages_user_ReceiverId",
                        column: x => x.ReceiverId,
                        principalTable: "user",
                        principalColumn: "user_id");
                    table.ForeignKey(
                        name: "FK_ChatMessages_user_SenderId",
                        column: x => x.SenderId,
                        principalTable: "user",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "company_profile",
                columns: table => new
                {
                    profile_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    website = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    city_id = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_profile", x => x.profile_id);
                    table.ForeignKey(
                        name: "FK_company_profile_city_city_id",
                        column: x => x.city_id,
                        principalTable: "city",
                        principalColumn: "city_id");
                    table.ForeignKey(
                        name: "FK_company_profile_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "notification",
                columns: table => new
                {
                    notification_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    is_read = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    date = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notification", x => x.notification_id);
                    table.ForeignKey(
                        name: "FK_notification_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TokenHash = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Fingerprint = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RevokedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_user_UserId",
                        column: x => x.UserId,
                        principalTable: "user",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "student_profile",
                columns: table => new
                {
                    profile_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    first_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    birth_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    faculty = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    city_id = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_profile", x => x.profile_id);
                    table.ForeignKey(
                        name: "FK_student_profile_city_city_id",
                        column: x => x.city_id,
                        principalTable: "city",
                        principalColumn: "city_id");
                    table.ForeignKey(
                        name: "FK_student_profile_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "internship",
                columns: table => new
                {
                    internship_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    company_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    duration_months = table.Column<int>(type: "int", nullable: false),
                    location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    date_posted = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    date_end = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_internship", x => x.internship_id);
                    table.ForeignKey(
                        name: "FK_internship_company_profile_company_id",
                        column: x => x.company_id,
                        principalTable: "company_profile",
                        principalColumn: "profile_id");
                });

            migrationBuilder.CreateTable(
                name: "document",
                columns: table => new
                {
                    document_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    path = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    upload_date = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    profile_id = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_document", x => x.document_id);
                    table.ForeignKey(
                        name: "FK_document_student_profile_profile_id",
                        column: x => x.profile_id,
                        principalTable: "student_profile",
                        principalColumn: "profile_id");
                });

            migrationBuilder.CreateTable(
                name: "student_education",
                columns: table => new
                {
                    education_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    profile_id = table.Column<int>(type: "int", nullable: false),
                    institution = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    study_program = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    study_level = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    start_year = table.Column<int>(type: "int", nullable: true),
                    end_year = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_education", x => x.education_id);
                    table.ForeignKey(
                        name: "FK_student_education_student_profile_profile_id",
                        column: x => x.profile_id,
                        principalTable: "student_profile",
                        principalColumn: "profile_id");
                });

            migrationBuilder.CreateTable(
                name: "student_technology",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    profile_id = table.Column<int>(type: "int", nullable: false),
                    technology_id = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_technology", x => x.Id);
                    table.ForeignKey(
                        name: "FK_student_technology_student_profile_profile_id",
                        column: x => x.profile_id,
                        principalTable: "student_profile",
                        principalColumn: "profile_id");
                    table.ForeignKey(
                        name: "FK_student_technology_technology_technology_id",
                        column: x => x.technology_id,
                        principalTable: "technology",
                        principalColumn: "technology_id");
                });

            migrationBuilder.CreateTable(
                name: "favorite_internship",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    profile_id = table.Column<int>(type: "int", nullable: false),
                    internship_id = table.Column<int>(type: "int", nullable: false),
                    date_added = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    InternshipId1 = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_favorite_internship", x => x.Id);
                    table.ForeignKey(
                        name: "FK_favorite_internship_internship_InternshipId1",
                        column: x => x.InternshipId1,
                        principalTable: "internship",
                        principalColumn: "internship_id");
                    table.ForeignKey(
                        name: "FK_favorite_internship_internship_internship_id",
                        column: x => x.internship_id,
                        principalTable: "internship",
                        principalColumn: "internship_id");
                    table.ForeignKey(
                        name: "FK_favorite_internship_student_profile_profile_id",
                        column: x => x.profile_id,
                        principalTable: "student_profile",
                        principalColumn: "profile_id");
                });

            migrationBuilder.CreateTable(
                name: "internship_technology",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    internship_id = table.Column<int>(type: "int", nullable: false),
                    technology_id = table.Column<int>(type: "int", nullable: false),
                    InternshipId1 = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_internship_technology", x => x.Id);
                    table.ForeignKey(
                        name: "FK_internship_technology_internship_InternshipId1",
                        column: x => x.InternshipId1,
                        principalTable: "internship",
                        principalColumn: "internship_id");
                    table.ForeignKey(
                        name: "FK_internship_technology_internship_internship_id",
                        column: x => x.internship_id,
                        principalTable: "internship",
                        principalColumn: "internship_id");
                    table.ForeignKey(
                        name: "FK_internship_technology_technology_technology_id",
                        column: x => x.technology_id,
                        principalTable: "technology",
                        principalColumn: "technology_id");
                });

            migrationBuilder.CreateTable(
                name: "student_internship",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    profile_id = table.Column<int>(type: "int", nullable: false),
                    internship_id = table.Column<int>(type: "int", nullable: false),
                    application_date = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    status_id = table.Column<int>(type: "int", nullable: true),
                    motivation_letter = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternshipId1 = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_internship", x => x.Id);
                    table.ForeignKey(
                        name: "FK_student_internship_application_status_status_id",
                        column: x => x.status_id,
                        principalTable: "application_status",
                        principalColumn: "status_id");
                    table.ForeignKey(
                        name: "FK_student_internship_internship_InternshipId1",
                        column: x => x.InternshipId1,
                        principalTable: "internship",
                        principalColumn: "internship_id");
                    table.ForeignKey(
                        name: "FK_student_internship_internship_internship_id",
                        column: x => x.internship_id,
                        principalTable: "internship",
                        principalColumn: "internship_id");
                    table.ForeignKey(
                        name: "FK_student_internship_student_profile_profile_id",
                        column: x => x.profile_id,
                        principalTable: "student_profile",
                        principalColumn: "profile_id");
                });

            migrationBuilder.CreateTable(
                name: "review",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    student_internship_id = table.Column<int>(type: "int", nullable: false),
                    rating = table.Column<int>(type: "int", nullable: false),
                    comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    date = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    StudentInternshipId1 = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_review", x => x.Id);
                    table.ForeignKey(
                        name: "FK_review_student_internship_StudentInternshipId1",
                        column: x => x.StudentInternshipId1,
                        principalTable: "student_internship",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_review_student_internship_student_internship_id",
                        column: x => x.student_internship_id,
                        principalTable: "student_internship",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ReceiverId",
                table: "ChatMessages",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_SenderId",
                table: "ChatMessages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_city_name",
                table: "city",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_company_profile_city_id",
                table: "company_profile",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_company_profile_user_id",
                table: "company_profile",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_document_profile_id",
                table: "document",
                column: "profile_id");

            migrationBuilder.CreateIndex(
                name: "IX_favorite_internship_internship_id",
                table: "favorite_internship",
                column: "internship_id");

            migrationBuilder.CreateIndex(
                name: "IX_favorite_internship_InternshipId1",
                table: "favorite_internship",
                column: "InternshipId1");

            migrationBuilder.CreateIndex(
                name: "IX_favorite_internship_profile_id_internship_id",
                table: "favorite_internship",
                columns: new[] { "profile_id", "internship_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_internship_company_id",
                table: "internship",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_internship_technology_internship_id_technology_id",
                table: "internship_technology",
                columns: new[] { "internship_id", "technology_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_internship_technology_InternshipId1",
                table: "internship_technology",
                column: "InternshipId1");

            migrationBuilder.CreateIndex(
                name: "IX_internship_technology_technology_id",
                table: "internship_technology",
                column: "technology_id");

            migrationBuilder.CreateIndex(
                name: "IX_notification_user_id",
                table: "notification",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId_TokenHash",
                table: "RefreshTokens",
                columns: new[] { "UserId", "TokenHash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_review_student_internship_id",
                table: "review",
                column: "student_internship_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_review_StudentInternshipId1",
                table: "review",
                column: "StudentInternshipId1",
                unique: true,
                filter: "[StudentInternshipId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_student_education_profile_id",
                table: "student_education",
                column: "profile_id");

            migrationBuilder.CreateIndex(
                name: "IX_student_internship_internship_id",
                table: "student_internship",
                column: "internship_id");

            migrationBuilder.CreateIndex(
                name: "IX_student_internship_InternshipId1",
                table: "student_internship",
                column: "InternshipId1");

            migrationBuilder.CreateIndex(
                name: "IX_student_internship_profile_id_internship_id",
                table: "student_internship",
                columns: new[] { "profile_id", "internship_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_student_internship_status_id",
                table: "student_internship",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_student_profile_city_id",
                table: "student_profile",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_student_profile_user_id",
                table: "student_profile",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_student_technology_profile_id_technology_id",
                table: "student_technology",
                columns: new[] { "profile_id", "technology_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_student_technology_technology_id",
                table: "student_technology",
                column: "technology_id");

            migrationBuilder.CreateIndex(
                name: "IX_technology_name",
                table: "technology",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_email",
                table: "user",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.DropTable(
                name: "document");

            migrationBuilder.DropTable(
                name: "favorite_internship");

            migrationBuilder.DropTable(
                name: "internship_technology");

            migrationBuilder.DropTable(
                name: "notification");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "review");

            migrationBuilder.DropTable(
                name: "student_education");

            migrationBuilder.DropTable(
                name: "student_technology");

            migrationBuilder.DropTable(
                name: "student_internship");

            migrationBuilder.DropTable(
                name: "technology");

            migrationBuilder.DropTable(
                name: "application_status");

            migrationBuilder.DropTable(
                name: "internship");

            migrationBuilder.DropTable(
                name: "student_profile");

            migrationBuilder.DropTable(
                name: "company_profile");

            migrationBuilder.DropTable(
                name: "city");

            migrationBuilder.DropTable(
                name: "user");
        }
    }
}
