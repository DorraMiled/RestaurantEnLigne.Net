using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tp4Auth.Data.Migrations
{
    /// <inheritdoc />
    public partial class addCommentaireOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Commentaire",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Commentaire",
                table: "Orders");
        }
    }
}
