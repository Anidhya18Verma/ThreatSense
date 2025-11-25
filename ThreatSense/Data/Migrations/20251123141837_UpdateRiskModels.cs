using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ThreatSense.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRiskModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RiskScore",
                table: "UserRiskProfiles",
                newName: "TotalRiskScore");

            migrationBuilder.RenameColumn(
                name: "ScoreImpact",
                table: "RiskEvents",
                newName: "RiskScoreChange");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "RiskEvents",
                newName: "Timestamp");

            migrationBuilder.CreateTable(
                name: "MissionTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    AssignedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MissionTasks", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MissionTasks");

            migrationBuilder.RenameColumn(
                name: "TotalRiskScore",
                table: "UserRiskProfiles",
                newName: "RiskScore");

            migrationBuilder.RenameColumn(
                name: "Timestamp",
                table: "RiskEvents",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "RiskScoreChange",
                table: "RiskEvents",
                newName: "ScoreImpact");
        }
    }
}
