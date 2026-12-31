using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HoshiBot.Data.Migrations
{
    /// <inheritdoc />
    public partial class TerritorySchedulePerRegion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StfcTerritorySchedules",
                columns: table => new
                {
                    TerritoryId = table.Column<int>(type: "integer", nullable: false),
                    RegionId = table.Column<int>(type: "integer", nullable: false),
                    Weekday = table.Column<int>(type: "integer", nullable: false),
                    CaptureTimeUtc = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StfcTerritorySchedules", x => new { x.TerritoryId, x.RegionId });
                    table.ForeignKey(
                        name: "FK_StfcTerritorySchedules_StfcRegions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "StfcRegions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StfcTerritorySchedules_StfcTerritories_TerritoryId",
                        column: x => x.TerritoryId,
                        principalTable: "StfcTerritories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StfcTerritorySchedules_RegionId",
                table: "StfcTerritorySchedules",
                column: "RegionId");

            // The single schedule was always the EU one. Durations came from a hardcoded per-tier
            // list; the first sync replaces them with the real per-zone values.
            migrationBuilder.Sql("""
                INSERT INTO "StfcTerritorySchedules" ("TerritoryId", "RegionId", "Weekday", "CaptureTimeUtc", "DurationMinutes")
                SELECT t."Id", r."Id", t."Weekday", t."CaptureTimeUtc",
                       CASE t."Tier" WHEN 2 THEN 45 WHEN 3 THEN 60 WHEN 4 THEN 60 ELSE 30 END
                FROM "StfcTerritories" t
                JOIN "StfcRegions" r ON r."Name" = 'EU'
                WHERE t."Weekday" IS NOT NULL AND t."CaptureTimeUtc" IS NOT NULL;
                """);

            // The sync skips a source version it has already ingested, and it ingested the current
            // one before it knew about schedules. Forget it, so US and APAC fill in on the next run
            // instead of staying empty until the next season.
            migrationBuilder.Sql("""DELETE FROM "TerritoryServiceSyncStates";""");

            migrationBuilder.DropColumn(
                name: "CaptureTimeUtc",
                table: "StfcTerritories");

            migrationBuilder.DropColumn(
                name: "Weekday",
                table: "StfcTerritories");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeOnly>(
                name: "CaptureTimeUtc",
                table: "StfcTerritories",
                type: "time without time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Weekday",
                table: "StfcTerritories",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "StfcTerritories" t
                SET "Weekday" = s."Weekday", "CaptureTimeUtc" = s."CaptureTimeUtc"
                FROM "StfcTerritorySchedules" s
                JOIN "StfcRegions" r ON r."Id" = s."RegionId" AND r."Name" = 'EU'
                WHERE s."TerritoryId" = t."Id";
                """);

            migrationBuilder.DropTable(
                name: "StfcTerritorySchedules");
        }
    }
}
