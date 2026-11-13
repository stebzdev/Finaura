using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finaura.Application.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFinancialPositionForImportedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_financial_positions_ReportingImportId_Code",
                table: "financial_positions");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "financial_positions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Currency",
                table: "financial_positions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "financial_positions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "financial_positions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<int>(
                name: "SourceRowNumber",
                table: "financial_positions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("""ALTER TABLE "financial_positions" ALTER COLUMN "SourceRowNumber" DROP DEFAULT;""");

            migrationBuilder.CreateIndex(
                name: "IX_financial_positions_ReportingImportId",
                table: "financial_positions",
                column: "ReportingImportId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_financial_positions_ReportingImportId",
                table: "financial_positions");

            migrationBuilder.DropColumn(
                name: "SourceRowNumber",
                table: "financial_positions");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "financial_positions",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Currency",
                table: "financial_positions",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "financial_positions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "financial_positions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateIndex(
                name: "IX_financial_positions_ReportingImportId_Code",
                table: "financial_positions",
                columns: new[] { "ReportingImportId", "Code" },
                unique: true);
        }
    }
}
