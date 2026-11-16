using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finaura.Application.Migrations
{
    /// <inheritdoc />
    public partial class AddReportingImportValidationIssues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "reporting_import_validation_issues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReportingImportId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Message = table.Column<string>(type: "text", nullable: false),
                    Severity = table.Column<int>(type: "integer", nullable: false),
                    SourceRowNumber = table.Column<int>(type: "integer", nullable: true),
                    Field = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporting_import_validation_issues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reporting_import_validation_issues_reporting_imports_Report~",
                        column: x => x.ReportingImportId,
                        principalTable: "reporting_imports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_reporting_import_validation_issues_ReportingImportId",
                table: "reporting_import_validation_issues",
                column: "ReportingImportId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "reporting_import_validation_issues");
        }
    }
}
