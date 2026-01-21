using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tp4Auth.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAvisToOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Avis",
                table: "Orders",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Avis",
                table: "Orders");
        }
    }
}
