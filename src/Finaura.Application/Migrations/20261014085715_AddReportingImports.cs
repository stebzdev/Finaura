using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finaura.Application.Migrations
{
    /// <inheritdoc />
    public partial class AddReportingImports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "reporting_imports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReportingPeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    OriginalFileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporting_imports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reporting_imports_reporting_periods_ReportingPeriodId",
                        column: x => x.ReportingPeriodId,
                        principalTable: "reporting_periods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_reporting_imports_ReportingPeriodId_Version",
                table: "reporting_imports",
                columns: new[] { "ReportingPeriodId", "Version" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "reporting_imports");
        }
    }
}
