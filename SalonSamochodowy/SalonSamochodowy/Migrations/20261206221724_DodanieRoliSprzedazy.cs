using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SalonSamochodowy.Migrations
{
    /// <inheritdoc />
    public partial class DodanieRoliSprzedazy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "rola",
                columns: table => new
                {
                    id_roli = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nazwa = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rola", x => x.id_roli);
                });

            migrationBuilder.CreateTable(
                name: "stopien",
                columns: table => new
                {
                    id_stop = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nazwa = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stopien", x => x.id_stop);
                });

            migrationBuilder.CreateTable(
                name: "pracownik",
                columns: table => new
                {
                    id_prac = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_roli = table.Column<int>(type: "integer", nullable: false),
                    id_stop = table.Column<int>(type: "integer", nullable: false),
                    imie = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    nazwisko = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    data_ur = table.Column<DateOnly>(type: "date", nullable: false),
                    data_zatr = table.Column<DateOnly>(type: "date", nullable: false),
                    nr_tel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pracownik", x => x.id_prac);
                    table.ForeignKey(
                        name: "FK_pracownik_rola_id_roli",
                        column: x => x.id_roli,
                        principalTable: "rola",
                        principalColumn: "id_roli",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pracownik_stopien_id_stop",
                        column: x => x.id_stop,
                        principalTable: "stopien",
                        principalColumn: "id_stop",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sprzedaz",
                columns: table => new
                {
                    id_sprzedazy = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_samochodu = table.Column<int>(type: "integer", nullable: false),
                    id_klienta = table.Column<int>(type: "integer", nullable: false),
                    id_prac = table.Column<int>(type: "integer", nullable: false),
                    data_sprzedazy = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    kwota = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sprzedaz", x => x.id_sprzedazy);
                    table.CheckConstraint("ck_sprzedaz_kwota", "kwota >= 0");
                    table.ForeignKey(
                        name: "FK_sprzedaz_klient_id_klienta",
                        column: x => x.id_klienta,
                        principalTable: "klient",
                        principalColumn: "id_klienta",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sprzedaz_pracownik_id_prac",
                        column: x => x.id_prac,
                        principalTable: "pracownik",
                        principalColumn: "id_prac",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sprzedaz_samochod_id_samochodu",
                        column: x => x.id_samochodu,
                        principalTable: "samochod",
                        principalColumn: "id_samochodu",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_pracownik_id_roli",
                table: "pracownik",
                column: "id_roli");

            migrationBuilder.CreateIndex(
                name: "IX_pracownik_id_stop",
                table: "pracownik",
                column: "id_stop");

            migrationBuilder.CreateIndex(
                name: "IX_sprzedaz_id_klienta",
                table: "sprzedaz",
                column: "id_klienta");

            migrationBuilder.CreateIndex(
                name: "IX_sprzedaz_id_prac",
                table: "sprzedaz",
                column: "id_prac");

            migrationBuilder.CreateIndex(
                name: "IX_sprzedaz_id_samochodu",
                table: "sprzedaz",
                column: "id_samochodu");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sprzedaz");

            migrationBuilder.DropTable(
                name: "pracownik");

            migrationBuilder.DropTable(
                name: "rola");

            migrationBuilder.DropTable(
                name: "stopien");
        }
    }
}
