using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ThreatSense.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRiskScoreFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RiskScore",
                table: "EmailScanResults",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RiskScore",
                table: "EmailScanResults");
        }
    }
}
