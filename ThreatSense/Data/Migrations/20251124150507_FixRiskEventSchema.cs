using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ThreatSense.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixRiskEventSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RiskScoreChange",
                table: "RiskEvents");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RiskScoreChange",
                table: "RiskEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
