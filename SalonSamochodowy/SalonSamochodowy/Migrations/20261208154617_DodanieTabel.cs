using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SalonSamochodowy.Migrations
{
    /// <inheritdoc />
    public partial class DodanieTabel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "kategoria_wyposazenia",
                columns: table => new
                {
                    id_kategorii = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nazwa = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kategoria_wyposazenia", x => x.id_kategorii);
                });

            migrationBuilder.CreateTable(
                name: "konfiguracja",
                columns: table => new
                {
                    id_konfig = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_modelu = table.Column<int>(type: "integer", nullable: false),
                    id_silnika = table.Column<int>(type: "integer", nullable: false),
                    id_klienta = table.Column<int>(type: "integer", nullable: false),
                    kolor = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cena = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    data_utw = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_konfiguracja", x => x.id_konfig);
                    table.ForeignKey(
                        name: "FK_konfiguracja_klient_id_klienta",
                        column: x => x.id_klienta,
                        principalTable: "klient",
                        principalColumn: "id_klienta",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_konfiguracja_model_id_modelu",
                        column: x => x.id_modelu,
                        principalTable: "model",
                        principalColumn: "id_modelu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_konfiguracja_silnik_id_silnika",
                        column: x => x.id_silnika,
                        principalTable: "silnik",
                        principalColumn: "id_silnika",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "serwis",
                columns: table => new
                {
                    id_serwisu = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_prac_ser = table.Column<int>(type: "integer", nullable: false),
                    id_prac_spr = table.Column<int>(type: "integer", nullable: false),
                    id_klienta = table.Column<int>(type: "integer", nullable: false),
                    id_samochodu = table.Column<int>(type: "integer", nullable: true),
                    vin_obcy = table.Column<string>(type: "character varying(17)", maxLength: 17, nullable: true),
                    model_obcy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    nr_rejestr_obcy = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    data_rozp = table.Column<DateOnly>(type: "date", nullable: false),
                    data_zak = table.Column<DateOnly>(type: "date", nullable: true),
                    opis = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_serwis", x => x.id_serwisu);
                    table.ForeignKey(
                        name: "FK_serwis_klient_id_klienta",
                        column: x => x.id_klienta,
                        principalTable: "klient",
                        principalColumn: "id_klienta",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_serwis_pracownik_id_prac_ser",
                        column: x => x.id_prac_ser,
                        principalTable: "pracownik",
                        principalColumn: "id_prac",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_serwis_pracownik_id_prac_spr",
                        column: x => x.id_prac_spr,
                        principalTable: "pracownik",
                        principalColumn: "id_prac",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_serwis_samochod_id_samochodu",
                        column: x => x.id_samochodu,
                        principalTable: "samochod",
                        principalColumn: "id_samochodu",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "wyposazenie",
                columns: table => new
                {
                    id_wypos = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_kategorii = table.Column<int>(type: "integer", nullable: false),
                    nazwa = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    opis = table.Column<string>(type: "text", nullable: true),
                    cena = table.Column<decimal>(type: "numeric(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_wyposazenie", x => x.id_wypos);
                    table.ForeignKey(
                        name: "FK_wyposazenie_kategoria_wyposazenia_id_kategorii",
                        column: x => x.id_kategorii,
                        principalTable: "kategoria_wyposazenia",
                        principalColumn: "id_kategorii",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "konfiguracja_wyposaz",
                columns: table => new
                {
                    id_konfig = table.Column<int>(type: "integer", nullable: false),
                    id_wypos = table.Column<int>(type: "integer", nullable: false),
                    cena = table.Column<decimal>(type: "numeric(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_konfiguracja_wyposaz", x => new { x.id_konfig, x.id_wypos });
                    table.ForeignKey(
                        name: "FK_konfiguracja_wyposaz_konfiguracja_id_konfig",
                        column: x => x.id_konfig,
                        principalTable: "konfiguracja",
                        principalColumn: "id_konfig",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_konfiguracja_wyposaz_wyposazenie_id_wypos",
                        column: x => x.id_wypos,
                        principalTable: "wyposazenie",
                        principalColumn: "id_wypos",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "model_wyposaz",
                columns: table => new
                {
                    id_modelu = table.Column<int>(type: "integer", nullable: false),
                    id_wypos = table.Column<int>(type: "integer", nullable: false),
                    cena = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    dostepnosc = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_model_wyposaz", x => new { x.id_modelu, x.id_wypos });
                    table.ForeignKey(
                        name: "FK_model_wyposaz_model_id_modelu",
                        column: x => x.id_modelu,
                        principalTable: "model",
                        principalColumn: "id_modelu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_model_wyposaz_wyposazenie_id_wypos",
                        column: x => x.id_wypos,
                        principalTable: "wyposazenie",
                        principalColumn: "id_wypos",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "samochod_wyposaz",
                columns: table => new
                {
                    id_samochodu = table.Column<int>(type: "integer", nullable: false),
                    id_wypos = table.Column<int>(type: "integer", nullable: false),
                    cena = table.Column<decimal>(type: "numeric(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_samochod_wyposaz", x => new { x.id_samochodu, x.id_wypos });
                    table.ForeignKey(
                        name: "FK_samochod_wyposaz_samochod_id_samochodu",
                        column: x => x.id_samochodu,
                        principalTable: "samochod",
                        principalColumn: "id_samochodu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_samochod_wyposaz_wyposazenie_id_wypos",
                        column: x => x.id_wypos,
                        principalTable: "wyposazenie",
                        principalColumn: "id_wypos",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "serwis_pomoc",
                columns: table => new
                {
                    id_serw_pom = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_serwisu = table.Column<int>(type: "integer", nullable: false),
                    id_wypos = table.Column<int>(type: "integer", nullable: false),
                    typ = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    nazwa = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ilosc = table.Column<int>(type: "integer", nullable: false),
                    cena = table.Column<decimal>(type: "numeric(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_serwis_pomoc", x => x.id_serw_pom);
                    table.ForeignKey(
                        name: "FK_serwis_pomoc_serwis_id_serwisu",
                        column: x => x.id_serwisu,
                        principalTable: "serwis",
                        principalColumn: "id_serwisu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_serwis_pomoc_wyposazenie_id_wypos",
                        column: x => x.id_wypos,
                        principalTable: "wyposazenie",
                        principalColumn: "id_wypos",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_konfiguracja_id_klienta",
                table: "konfiguracja",
                column: "id_klienta");

            migrationBuilder.CreateIndex(
                name: "IX_konfiguracja_id_modelu",
                table: "konfiguracja",
                column: "id_modelu");

            migrationBuilder.CreateIndex(
                name: "IX_konfiguracja_id_silnika",
                table: "konfiguracja",
                column: "id_silnika");

            migrationBuilder.CreateIndex(
                name: "IX_konfiguracja_wyposaz_id_wypos",
                table: "konfiguracja_wyposaz",
                column: "id_wypos");

            migrationBuilder.CreateIndex(
                name: "IX_model_wyposaz_id_wypos",
                table: "model_wyposaz",
                column: "id_wypos");

            migrationBuilder.CreateIndex(
                name: "IX_samochod_wyposaz_id_wypos",
                table: "samochod_wyposaz",
                column: "id_wypos");

            migrationBuilder.CreateIndex(
                name: "IX_serwis_id_klienta",
                table: "serwis",
                column: "id_klienta");

            migrationBuilder.CreateIndex(
                name: "IX_serwis_id_prac_ser",
                table: "serwis",
                column: "id_prac_ser");

            migrationBuilder.CreateIndex(
                name: "IX_serwis_id_prac_spr",
                table: "serwis",
                column: "id_prac_spr");

            migrationBuilder.CreateIndex(
                name: "IX_serwis_id_samochodu",
                table: "serwis",
                column: "id_samochodu");

            migrationBuilder.CreateIndex(
                name: "IX_serwis_pomoc_id_serwisu",
                table: "serwis_pomoc",
                column: "id_serwisu");

            migrationBuilder.CreateIndex(
                name: "IX_serwis_pomoc_id_wypos",
                table: "serwis_pomoc",
                column: "id_wypos");

            migrationBuilder.CreateIndex(
                name: "IX_wyposazenie_id_kategorii",
                table: "wyposazenie",
                column: "id_kategorii");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "konfiguracja_wyposaz");

            migrationBuilder.DropTable(
                name: "model_wyposaz");

            migrationBuilder.DropTable(
                name: "samochod_wyposaz");

            migrationBuilder.DropTable(
                name: "serwis_pomoc");

            migrationBuilder.DropTable(
                name: "konfiguracja");

            migrationBuilder.DropTable(
                name: "serwis");

            migrationBuilder.DropTable(
                name: "wyposazenie");

            migrationBuilder.DropTable(
                name: "kategoria_wyposazenia");
        }
    }
}
