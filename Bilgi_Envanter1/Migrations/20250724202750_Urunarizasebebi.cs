using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilgi_Envanter1.Migrations
{
    /// <inheritdoc />
    public partial class Urunarizasebebi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArizaSebebi",
                table: "Urunler",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArizaSebebi",
                table: "Urunler");
        }
    }
}
