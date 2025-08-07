using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilgi_Envanter1.Migrations
{
    /// <inheritdoc />
    public partial class YenilenmisUrun : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AtamaSayisi",
                table: "Urunler",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "EklenmeTarihi",
                table: "Urunler",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "EkleyenAdmin",
                table: "Urunler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ServiseGidisSayisi",
                table: "Urunler",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UrunDurumu",
                table: "Urunler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AtamaSayisi",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "EklenmeTarihi",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "EkleyenAdmin",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "ServiseGidisSayisi",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "UrunDurumu",
                table: "Urunler");
        }
    }
}
