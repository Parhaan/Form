using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SekolahProject.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FormNilais",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NomorIjazah = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NilaiMatematika = table.Column<double>(type: "double", nullable: false),
                    NilaiIPS = table.Column<double>(type: "double", nullable: false),
                    NilaiIPA = table.Column<double>(type: "double", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormNilais", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Mahasiswas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nama = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nim = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mahasiswas", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FormDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    MahasiswaId = table.Column<int>(type: "int", nullable: false),
                    FormNilaiId = table.Column<int>(type: "int", nullable: false),
                    TanggalInput = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormDetails_FormNilais_FormNilaiId",
                        column: x => x.FormNilaiId,
                        principalTable: "FormNilais",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FormDetails_Mahasiswas_MahasiswaId",
                        column: x => x.MahasiswaId,
                        principalTable: "Mahasiswas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "FormNilais",
                columns: new[] { "Id", "NilaiIPA", "NilaiIPS", "NilaiMatematika", "NomorIjazah" },
                values: new object[] { 1, 85.0, 88.0, 90.0, "IJZ-2026-BDG" });

            migrationBuilder.InsertData(
                table: "Mahasiswas",
                columns: new[] { "Id", "Nama", "Nim" },
                values: new object[] { 1, "Parhan Si Ketua", "12345678" });

            migrationBuilder.InsertData(
                table: "FormDetails",
                columns: new[] { "Id", "FormNilaiId", "MahasiswaId", "TanggalInput" },
                values: new object[] { 1, 1, 1, new DateTime(2026, 1, 19, 10, 49, 31, 322, DateTimeKind.Local).AddTicks(2098) });

            migrationBuilder.CreateIndex(
                name: "IX_FormDetails_FormNilaiId",
                table: "FormDetails",
                column: "FormNilaiId");

            migrationBuilder.CreateIndex(
                name: "IX_FormDetails_MahasiswaId",
                table: "FormDetails",
                column: "MahasiswaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FormDetails");

            migrationBuilder.DropTable(
                name: "FormNilais");

            migrationBuilder.DropTable(
                name: "Mahasiswas");
        }
    }
}
