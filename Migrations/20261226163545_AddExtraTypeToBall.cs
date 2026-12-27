using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KrikbuzzLive.API.Migrations
{
    /// <inheritdoc />
    public partial class AddExtraTypeToBall : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExtraType",
                table: "Balls",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExtraType",
                table: "Balls");
        }
    }
}
