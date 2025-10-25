using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Archvet.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "psy",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    idOsoby = table.Column<int>(type: "int", nullable: false),
                    idOjca = table.Column<int>(type: "int", nullable: false),
                    idMatki = table.Column<int>(type: "int", nullable: false),
                    imie = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    plec = table.Column<int>(type: "int", nullable: false),
                    rasa = table.Column<int>(type: "int", nullable: false),
                    dataUrodzenia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    numerRejestracyjny = table.Column<int>(type: "int", nullable: false),
                    numerMikroczipa = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    tatuaz = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    hodowla = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    krajPochodzenia = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    masc = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    wzrostCm = table.Column<double>(type: "float", nullable: true),
                    wagaKg = table.Column<double>(type: "float", nullable: true),
                    typSiersci = table.Column<int>(type: "int", nullable: true),
                    znakiSzczegolne = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    zdjeciePsa = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    uwagi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_psy", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "psy");
        }
    }
}
