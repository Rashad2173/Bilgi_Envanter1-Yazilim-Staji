using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilgi_Envanter1.Migrations
{
    /// <inheritdoc />
    public partial class YenilenmisDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Adminler",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adminler", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Konumlar",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KonumAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Konumlar", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Urunler",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SeriNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CalisiyorMu = table.Column<bool>(type: "bit", nullable: false),
                    BostaMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urunler", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Birimler",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BirimAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KonumID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Birimler", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Birimler_Konumlar_KonumID",
                        column: x => x.KonumID,
                        principalTable: "Konumlar",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kisiler",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KonumID = table.Column<int>(type: "int", nullable: false),
                    BirimID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kisiler", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Kisiler_Birimler_BirimID",
                        column: x => x.BirimID,
                        principalTable: "Birimler",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Kisiler_Konumlar_KonumID",
                        column: x => x.KonumID,
                        principalTable: "Konumlar",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Depolar",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminID = table.Column<int>(type: "int", nullable: false),
                    UrunID = table.Column<int>(type: "int", nullable: false),
                    KisiID = table.Column<int>(type: "int", nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    SeriNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktivmi = table.Column<bool>(type: "bit", nullable: false),
                    OncekiKisiID = table.Column<int>(type: "int", nullable: true),
                    DepodanMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Depolar", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Depolar_Adminler_AdminID",
                        column: x => x.AdminID,
                        principalTable: "Adminler",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Depolar_Kisiler_KisiID",
                        column: x => x.KisiID,
                        principalTable: "Kisiler",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Depolar_Kisiler_OncekiKisiID",
                        column: x => x.OncekiKisiID,
                        principalTable: "Kisiler",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Depolar_Urunler_UrunID",
                        column: x => x.UrunID,
                        principalTable: "Urunler",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Birimler_KonumID",
                table: "Birimler",
                column: "KonumID");

            migrationBuilder.CreateIndex(
                name: "IX_Depolar_AdminID",
                table: "Depolar",
                column: "AdminID");

            migrationBuilder.CreateIndex(
                name: "IX_Depolar_KisiID",
                table: "Depolar",
                column: "KisiID");

            migrationBuilder.CreateIndex(
                name: "IX_Depolar_OncekiKisiID",
                table: "Depolar",
                column: "OncekiKisiID");

            migrationBuilder.CreateIndex(
                name: "IX_Depolar_UrunID",
                table: "Depolar",
                column: "UrunID");

            migrationBuilder.CreateIndex(
                name: "IX_Kisiler_BirimID",
                table: "Kisiler",
                column: "BirimID");

            migrationBuilder.CreateIndex(
                name: "IX_Kisiler_KonumID",
                table: "Kisiler",
                column: "KonumID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Depolar");

            migrationBuilder.DropTable(
                name: "Adminler");

            migrationBuilder.DropTable(
                name: "Kisiler");

            migrationBuilder.DropTable(
                name: "Urunler");

            migrationBuilder.DropTable(
                name: "Birimler");

            migrationBuilder.DropTable(
                name: "Konumlar");
        }
    }
}
