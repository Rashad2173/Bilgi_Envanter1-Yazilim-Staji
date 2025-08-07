using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilgi_Envanter1.Migrations
{
    /// <inheritdoc />
    public partial class Depoguncelleme2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Depolar_Kisiler_KisiID",
                table: "Depolar");

            migrationBuilder.AlterColumn<int>(
                name: "KisiID",
                table: "Depolar",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Depolar_Kisiler_KisiID",
                table: "Depolar",
                column: "KisiID",
                principalTable: "Kisiler",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Depolar_Kisiler_KisiID",
                table: "Depolar");

            migrationBuilder.AlterColumn<int>(
                name: "KisiID",
                table: "Depolar",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Depolar_Kisiler_KisiID",
                table: "Depolar",
                column: "KisiID",
                principalTable: "Kisiler",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
