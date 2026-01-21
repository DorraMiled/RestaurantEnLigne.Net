using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tp4Auth.Data.Migrations
{
    /// <inheritdoc />
    public partial class mg4commentaire : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Commentaire",
                table: "OrderItems",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Commentaire",
                table: "OrderItems");
        }
    }
}
