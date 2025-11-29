using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataQuality.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DivergenceRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PositionData = table.Column<string>(type: "jsonb", nullable: false),
                    HistoricalData = table.Column<string>(type: "jsonb", nullable: false),
                    MahalanobisDistance = table.Column<double>(type: "double precision", nullable: false),
                    LLMResponse = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DivergenceRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FixedIncomePositions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Indexer = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    MaturityDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CurvePrice = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    MarketPrice = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    CurveInterestRate = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    MarketInterestRate = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixedIncomePositions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HistoricalPositions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Indexer = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    MaturityDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CurvePrice = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    MarketPrice = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    CurveInterestRate = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    MarketInterestRate = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoricalPositions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ValidationParameters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParameterKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ParameterValue = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValidationParameters", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DivergenceRecords_CreatedAt",
                table: "DivergenceRecords",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_FixedIncomePositions_Date",
                table: "FixedIncomePositions",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_FixedIncomePositions_Type_Indexer_MaturityDate",
                table: "FixedIncomePositions",
                columns: new[] { "Type", "Indexer", "MaturityDate" });

            migrationBuilder.CreateIndex(
                name: "IX_HistoricalPositions_CreatedAt",
                table: "HistoricalPositions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricalPositions_Type_Indexer_MaturityDate",
                table: "HistoricalPositions",
                columns: new[] { "Type", "Indexer", "MaturityDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ValidationParameters_ParameterKey",
                table: "ValidationParameters",
                column: "ParameterKey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DivergenceRecords");

            migrationBuilder.DropTable(
                name: "FixedIncomePositions");

            migrationBuilder.DropTable(
                name: "HistoricalPositions");

            migrationBuilder.DropTable(
                name: "ValidationParameters");
        }
    }
}
