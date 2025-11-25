using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ThreatSense.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSeverityColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Severity",
                table: "EmailScanResults",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Severity",
                table: "EmailScanResults");
        }
    }
}
