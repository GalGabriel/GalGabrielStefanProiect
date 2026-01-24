using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GalGabrielStefanProiect.Migrations
{
    /// <inheritdoc />
    public partial class AddStudio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Studio",
                table: "Game");

            migrationBuilder.AddColumn<int>(
                name: "StudioID",
                table: "Game",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Studio",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudioName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Studio", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Game_StudioID",
                table: "Game",
                column: "StudioID");

            migrationBuilder.AddForeignKey(
                name: "FK_Game_Studio_StudioID",
                table: "Game",
                column: "StudioID",
                principalTable: "Studio",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Game_Studio_StudioID",
                table: "Game");

            migrationBuilder.DropTable(
                name: "Studio");

            migrationBuilder.DropIndex(
                name: "IX_Game_StudioID",
                table: "Game");

            migrationBuilder.DropColumn(
                name: "StudioID",
                table: "Game");

            migrationBuilder.AddColumn<string>(
                name: "Studio",
                table: "Game",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
