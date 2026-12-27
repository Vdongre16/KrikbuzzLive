using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KrikbuzzLive.API.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueBallSequence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MatchId",
                table: "Balls",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Balls_MatchId_Seq",
                table: "Balls",
                columns: new[] { "MatchId", "Seq" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Balls_MatchId_Seq",
                table: "Balls");

            migrationBuilder.AlterColumn<string>(
                name: "MatchId",
                table: "Balls",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
