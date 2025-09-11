using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace back.Migrations
{
    /// <inheritdoc />
    public partial class FixStreakAchievementandConnection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "achievements_streak_achievement_id_fkey",
                table: "achievements");

            migrationBuilder.DropIndex(
                name: "IX_achievements_streak_achievement_id",
                table: "achievements");

            migrationBuilder.DropColumn(
                name: "streak_achievement_id",
                table: "achievements");

            migrationBuilder.CreateTable(
                name: "multi_streaks_achievements",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    achievement_id = table.Column<int>(type: "integer", nullable: false),
                    streak_achievement_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("multi_streaks_achievements_pkey", x => x.id);
                    table.ForeignKey(
                        name: "multi_streaks_achievements_achievement_id_fkey",
                        column: x => x.achievement_id,
                        principalTable: "achievements",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "multi_streaks_achievements_streak_achievement_id_fkey",
                        column: x => x.streak_achievement_id,
                        principalTable: "streak_achievements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_multi_streaks_achievements_achievement_id",
                table: "multi_streaks_achievements",
                column: "achievement_id");

            migrationBuilder.CreateIndex(
                name: "IX_multi_streaks_achievements_streak_achievement_id",
                table: "multi_streaks_achievements",
                column: "streak_achievement_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "multi_streaks_achievements");

            migrationBuilder.AddColumn<int>(
                name: "streak_achievement_id",
                table: "achievements",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_achievements_streak_achievement_id",
                table: "achievements",
                column: "streak_achievement_id");

            migrationBuilder.AddForeignKey(
                name: "achievements_streak_achievement_id_fkey",
                table: "achievements",
                column: "streak_achievement_id",
                principalTable: "streak_achievements",
                principalColumn: "id");
        }
    }
}
