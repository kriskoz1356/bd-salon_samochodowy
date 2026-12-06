using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SalonSamochodowy.Migrations
{
    /// <inheritdoc />
    public partial class AktualizacjaBazy06122026 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Klienci",
                table: "Klienci");

            migrationBuilder.RenameTable(
                name: "Klienci",
                newName: "klient");

            migrationBuilder.RenameColumn(
                name: "Nazwisko",
                table: "klient",
                newName: "nazwisko");

            migrationBuilder.RenameColumn(
                name: "Imie",
                table: "klient",
                newName: "imie");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "klient",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Telefon",
                table: "klient",
                newName: "nr_tel");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "klient",
                newName: "id_klienta");

            migrationBuilder.AlterColumn<string>(
                name: "nazwisko",
                table: "klient",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "imie",
                table: "klient",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "klient",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "nr_tel",
                table: "klient",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "PK_klient",
                table: "klient",
                column: "id_klienta");

            migrationBuilder.CreateTable(
                name: "model",
                columns: table => new
                {
                    id_modelu = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nazwa = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    typ_nadwozia = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_model", x => x.id_modelu);
                });

            migrationBuilder.CreateTable(
                name: "silnik",
                columns: table => new
                {
                    id_silnika = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    paliwo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    pojemnosc = table.Column<decimal>(type: "numeric(5,2)", nullable: false),
                    moc = table.Column<int>(type: "integer", nullable: false),
                    skrzynia_bieg = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_silnik", x => x.id_silnika);
                });

            migrationBuilder.CreateTable(
                name: "status",
                columns: table => new
                {
                    id_statusu = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nazwa = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_status", x => x.id_statusu);
                });

            migrationBuilder.CreateTable(
                name: "samochod",
                columns: table => new
                {
                    id_samochodu = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    vin = table.Column<string>(type: "character varying(17)", maxLength: 17, nullable: false),
                    id_modelu = table.Column<int>(type: "integer", nullable: false),
                    id_silnika = table.Column<int>(type: "integer", nullable: false),
                    id_statusu = table.Column<int>(type: "integer", nullable: false),
                    rok_produkcji = table.Column<int>(type: "integer", nullable: false),
                    kolor = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    przebieg = table.Column<int>(type: "integer", nullable: false),
                    cena = table.Column<decimal>(type: "numeric(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_samochod", x => x.id_samochodu);
                    table.CheckConstraint("ck_samochod_cena", "cena >= 0");
                    table.CheckConstraint("ck_samochod_przebieg", "przebieg >= 0");
                    table.CheckConstraint("ck_samochod_rok", "rok_produkcji BETWEEN 1900 AND 2100");
                    table.ForeignKey(
                        name: "FK_samochod_model_id_modelu",
                        column: x => x.id_modelu,
                        principalTable: "model",
                        principalColumn: "id_modelu",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_samochod_silnik_id_silnika",
                        column: x => x.id_silnika,
                        principalTable: "silnik",
                        principalColumn: "id_silnika",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_samochod_status_id_statusu",
                        column: x => x.id_statusu,
                        principalTable: "status",
                        principalColumn: "id_statusu",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_samochod_id_modelu",
                table: "samochod",
                column: "id_modelu");

            migrationBuilder.CreateIndex(
                name: "IX_samochod_id_silnika",
                table: "samochod",
                column: "id_silnika");

            migrationBuilder.CreateIndex(
                name: "IX_samochod_id_statusu",
                table: "samochod",
                column: "id_statusu");

            migrationBuilder.CreateIndex(
                name: "IX_samochod_vin",
                table: "samochod",
                column: "vin",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "samochod");

            migrationBuilder.DropTable(
                name: "model");

            migrationBuilder.DropTable(
                name: "silnik");

            migrationBuilder.DropTable(
                name: "status");

            migrationBuilder.DropPrimaryKey(
                name: "PK_klient",
                table: "klient");

            migrationBuilder.RenameTable(
                name: "klient",
                newName: "Klienci");

            migrationBuilder.RenameColumn(
                name: "nazwisko",
                table: "Klienci",
                newName: "Nazwisko");

            migrationBuilder.RenameColumn(
                name: "imie",
                table: "Klienci",
                newName: "Imie");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "Klienci",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "nr_tel",
                table: "Klienci",
                newName: "Telefon");

            migrationBuilder.RenameColumn(
                name: "id_klienta",
                table: "Klienci",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "Nazwisko",
                table: "Klienci",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Imie",
                table: "Klienci",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Klienci",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Klienci",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Klienci",
                table: "Klienci",
                column: "Id");
        }
    }
}
