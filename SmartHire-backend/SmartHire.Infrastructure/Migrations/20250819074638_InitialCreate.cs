using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartHire.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoleID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IsAproved = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Employers",
                columns: table => new
                {
                    EmployerID = table.Column<int>(type: "int", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Industry = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employers", x => x.EmployerID);
                    table.ForeignKey(
                        name: "FK_Employers_Users_EmployerID",
                        column: x => x.EmployerID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobSeekers",
                columns: table => new
                {
                    JobSeekerID = table.Column<int>(type: "int", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LinkedInURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PortfolioURL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Experience = table.Column<int>(type: "int", nullable: false),
                    Skills = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Education = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobSeekers", x => x.JobSeekerID);
                    table.ForeignKey(
                        name: "FK_JobSeekers_Users_JobSeekerID",
                        column: x => x.JobSeekerID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Jobs",
                columns: table => new
                {
                    JobID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployerID = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CTC = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jobs", x => x.JobID);
                    table.ForeignKey(
                        name: "FK_Jobs_Employers_EmployerID",
                        column: x => x.EmployerID,
                        principalTable: "Employers",
                        principalColumn: "EmployerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Resumes",
                columns: table => new
                {
                    ResumeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    CoverLetter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UploadedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JobSeekerID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resumes", x => x.ResumeID);
                    table.ForeignKey(
                        name: "FK_Resumes_JobSeekers_JobSeekerID",
                        column: x => x.JobSeekerID,
                        principalTable: "JobSeekers",
                        principalColumn: "JobSeekerID");
                    table.ForeignKey(
                        name: "FK_Resumes_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table => new
                {
                    ApplicationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobID = table.Column<int>(type: "int", nullable: false),
                    JobSeekerID = table.Column<int>(type: "int", nullable: false),
                    ResumeID = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppliedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications", x => x.ApplicationID);
                    table.ForeignKey(
                        name: "FK_Applications_JobSeekers_JobSeekerID",
                        column: x => x.JobSeekerID,
                        principalTable: "JobSeekers",
                        principalColumn: "JobSeekerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Applications_Jobs_JobID",
                        column: x => x.JobID,
                        principalTable: "Jobs",
                        principalColumn: "JobID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Applications_Resumes_ResumeID",
                        column: x => x.ResumeID,
                        principalTable: "Resumes",
                        principalColumn: "ResumeID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleID", "RoleName" },
                values: new object[,]
                {
                    { "admin", "Admin" },
                    { "employer", "Employer" },
                    { "seeker", "JobSeeker" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserID", "CreatedAt", "Email", "FullName", "IsActive", "IsAproved", "PasswordHash", "RoleID" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "smarthireportal@gmail.com", "admin", true, true, "$2a$11$ylIInnlCymm/MuvD2edM8edH4kxurRdAUQk63JtCVVh8aaUfTnq8.", "admin" },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "harshitha@gmail.com", "Harshitha", true, true, "$2a$11$jDsDeZqBX512nF3JsN3.6uC7I//tDJ4FleKzDF387pS/Im15P8oyG", "employer" },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "anjani@email.com", "Anjani", true, true, "$2a$11$zG5XUdYEmYuM3WB1GD4wDO0QgVlOtP618cL3miyJz2Ev0FUgZEx86", "seeker" }
                });

            migrationBuilder.InsertData(
                table: "Employers",
                columns: new[] { "EmployerID", "CompanyName", "ContactNumber", "Designation", "Industry", "Website" },
                values: new object[] { 2, "Tech Innovations Ltd.", "9876543210", "CTO", "Information Technology", "https://techinnovations.com" });

            migrationBuilder.InsertData(
                table: "JobSeekers",
                columns: new[] { "JobSeekerID", "Address", "Bio", "Education", "Experience", "Gender", "LinkedInURL", "PhoneNumber", "PortfolioURL", "Skills" },
                values: new object[] { 3, "Chennai, India", "Passionate full-stack developer eager to build scalable applications.", "B.Tech in Computer Science", 2, "Male", "https://linkedin.com/in/jobseeker", "9876543211", "https://portfolio.com/jobseeker", "C#, ASP.NET Core, SQL, React" });

            migrationBuilder.InsertData(
                table: "Resumes",
                columns: new[] { "ResumeID", "CoverLetter", "FilePath", "JobSeekerID", "UploadedOn", "UserID" },
                values: new object[] { 1, "Resume", "https://cloudresumes.blob.core.windows.net/resumes/60f25883-2df9-47c4-a420-892ffad98286.pdf", null, new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 });

            migrationBuilder.InsertData(
                table: "Jobs",
                columns: new[] { "JobID", "CTC", "Category", "CompanyLocation", "Description", "EmployerID", "ExpiryDate", "IsActive", "PostedDate", "Title" },
                values: new object[,]
                {
                    { 1, "₹8–10 LPA", "Software Development", "Hyderabad, India", "Build and maintain ASP.NET Core web apps; work with EF Core, SQL Server, and REST APIs.", 2, new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Full Stack .NET Developer" },
                    { 2, "₹6–8 LPA", "Design", "Remote", "Design responsive web and mobile layouts; work with Figma and component libraries.", 2, new DateTime(2025, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "UI/UX Designer" },
                    { 3, "₹7–9 LPA", "Data & Analytic", "Bengaluru, India", "ETL, dashboards, SQL, Power BI; collaborate with product teams.", 2, new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Data Analyst" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Applications_JobID_JobSeekerID",
                table: "Applications",
                columns: new[] { "JobID", "JobSeekerID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Applications_JobSeekerID",
                table: "Applications",
                column: "JobSeekerID");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_ResumeID",
                table: "Applications",
                column: "ResumeID");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_EmployerID",
                table: "Jobs",
                column: "EmployerID");

            migrationBuilder.CreateIndex(
                name: "IX_Jobs_Title_EmployerID",
                table: "Jobs",
                columns: new[] { "Title", "EmployerID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Resumes_JobSeekerID",
                table: "Resumes",
                column: "JobSeekerID");

            migrationBuilder.CreateIndex(
                name: "IX_Resumes_UserID",
                table: "Resumes",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleID",
                table: "Users",
                column: "RoleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "Jobs");

            migrationBuilder.DropTable(
                name: "Resumes");

            migrationBuilder.DropTable(
                name: "Employers");

            migrationBuilder.DropTable(
                name: "JobSeekers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
