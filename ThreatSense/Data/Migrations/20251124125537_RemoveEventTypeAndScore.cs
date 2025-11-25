using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ThreatSense.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveEventTypeAndScore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EventType",
                table: "RiskEvents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Score",
                table: "RiskEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EventType",
                table: "RiskEvents");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "RiskEvents");
        }
    }
}
