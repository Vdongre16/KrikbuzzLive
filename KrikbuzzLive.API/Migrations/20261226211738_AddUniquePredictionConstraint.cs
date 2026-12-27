using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KrikbuzzLive.API.Migrations
{
    /// <inheritdoc />
    public partial class AddUniquePredictionConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MatchId",
                table: "Predictions",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Predictions_UserId_MatchId_Innings_OverNumber",
                table: "Predictions",
                columns: new[] { "UserId", "MatchId", "Innings", "OverNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Predictions_UserId_MatchId_Innings_OverNumber",
                table: "Predictions");

            migrationBuilder.AlterColumn<string>(
                name: "MatchId",
                table: "Predictions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
