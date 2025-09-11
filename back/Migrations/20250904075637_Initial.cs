using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace back.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bonus_achievements",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "text", nullable: false),
                    min_count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("bonus_achievements_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "streak_achievements",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "text", nullable: false),
                    min_count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("streak_achievements_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "achievements",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    completed_tasks = table.Column<int>(type: "integer", nullable: false),
                    total_points = table.Column<int>(type: "integer", nullable: false),
                    date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    achievement_bonus_id = table.Column<int>(type: "integer", nullable: false),
                    streak_achievement_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("achievements_pkey", x => x.id);
                    table.ForeignKey(
                        name: "achievements_bonus_achievement_id_fkey",
                        column: x => x.achievement_bonus_id,
                        principalTable: "bonus_achievements",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "achievements_streak_achievement_id_fkey",
                        column: x => x.streak_achievement_id,
                        principalTable: "streak_achievements",
                        principalColumn: "id");
                });

            migrationBuilder.InsertData(
                table: "bonus_achievements",
                columns: new[] { "id", "min_count", "title" },
                values: new object[,]
                {
                    { 1, 1, "Πρώτα Βήματα" },
                    { 2, 10, "Παραγωγικός" },
                    { 3, 50, "Todo Master" }
                });

            migrationBuilder.InsertData(
                table: "streak_achievements",
                columns: new[] { "id", "min_count", "title" },
                values: new object[,]
                {
                    { 1, 2, "Δύο Μέρες" },
                    { 2, 7, "Εβδομάδα" },
                    { 3, 3, "Ταχύτητα" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_achievements_achievement_bonus_id",
                table: "achievements",
                column: "achievement_bonus_id");

            migrationBuilder.CreateIndex(
                name: "IX_achievements_streak_achievement_id",
                table: "achievements",
                column: "streak_achievement_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "achievements");

            migrationBuilder.DropTable(
                name: "bonus_achievements");

            migrationBuilder.DropTable(
                name: "streak_achievements");
        }
    }
}
