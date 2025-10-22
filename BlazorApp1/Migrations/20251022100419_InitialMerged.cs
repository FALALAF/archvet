using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class InitialMerged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRole",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRole", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUser",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUser", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "hod_adres",
                columns: table => new
                {
                    id_adres = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    typ_adresu = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    panstwo = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    miejscowosc = table.Column<string>(type: "varchar(120)", unicode: false, maxLength: 120, nullable: true),
                    adres = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    e_mail = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: true),
                    www = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: true),
                    telefon = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    mobile = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    tabela = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: true),
                    hod_osoby_id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    id_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_adres_pk", x => x.id_adres);
                });

            migrationBuilder.CreateTable(
                name: "hod_hodowla",
                columns: table => new
                {
                    id_hodowli = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_hodowla_pk", x => x.id_hodowli);
                });

            migrationBuilder.CreateTable(
                name: "hod_kategoria_uslugi",
                columns: table => new
                {
                    id_kat_uslugi = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    opis = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_kategoria_uslugi_pk", x => x.id_kat_uslugi);
                });

            migrationBuilder.CreateTable(
                name: "hod_klasa",
                columns: table => new
                {
                    KLASA_ID = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NAZWA = table.Column<string>(type: "varchar(80)", unicode: false, maxLength: 80, nullable: true),
                    OD_ILE_MIESIECY = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    DO_ILE_MIESIECY = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    TYP_OCENY = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_klasa_id_pk", x => x.KLASA_ID);
                });

            migrationBuilder.CreateTable(
                name: "hod_organizacje",
                columns: table => new
                {
                    id_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    typ_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    panstwowosc = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    siedziba = table.Column<string>(type: "varchar(120)", unicode: false, maxLength: 120, nullable: true),
                    data_rejestracji = table.Column<DateOnly>(type: "date", nullable: true),
                    miejsce_rejestracji = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_organizacje_pk", x => x.id_organizacji);
                });

            migrationBuilder.CreateTable(
                name: "hod_osoby",
                columns: table => new
                {
                    id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwisko = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    imie = table.Column<string>(type: "varchar(120)", unicode: false, maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_osoby_pk", x => x.id_osoba);
                });

            migrationBuilder.CreateTable(
                name: "hod_plec",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric(18,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hod_plec", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "hod_rasy",
                columns: table => new
                {
                    ID_RASY = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(120)", unicode: false, maxLength: 120, nullable: true),
                    grupa = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    is_fci = table.Column<string>(type: "varchar(1)", unicode: false, maxLength: 1, nullable: true),
                    nr_grupy = table.Column<decimal>(type: "numeric(2,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_rasy_pk", x => x.ID_RASY);
                });

            migrationBuilder.CreateTable(
                name: "hod_ring",
                columns: table => new
                {
                    id_ringu = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(120)", unicode: false, maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_ring_pk", x => x.id_ringu);
                });

            migrationBuilder.CreateTable(
                name: "hod_role",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    slug = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    czy_admin = table.Column<decimal>(type: "numeric(3,0)", nullable: true),
                    spotkanie = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    klient = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    usluga = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    uzytkownik = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    ustawienia_systemowe = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    ustawienia_uzytkownika = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_role_pk", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "hod_specjalizacja",
                columns: table => new
                {
                    id_specjalizacja = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    typ = table.Column<string>(type: "varchar(80)", unicode: false, maxLength: 80, nullable: true),
                    Nazwa = table.Column<string>(type: "varchar(80)", unicode: false, maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_specjalizacja_pk", x => x.id_specjalizacja);
                });

            migrationBuilder.CreateTable(
                name: "hod_tytuly",
                columns: table => new
                {
                    id_tytulu = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_tytuly_pk", x => x.id_tytulu);
                });

            migrationBuilder.CreateTable(
                name: "hod_ustawienia",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(512)", unicode: false, maxLength: 512, nullable: true),
                    wartosc = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_ustawienia_pk", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "hod_wersja",
                columns: table => new
                {
                    wersja = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "hod_wystwa",
                columns: table => new
                {
                    id_wystwa = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    ranga = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    panstwo = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    adres = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    miasto = table.Column<string>(type: "varchar(80)", unicode: false, maxLength: 80, nullable: true),
                    dane_gps = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    data_od = table.Column<DateOnly>(type: "date", nullable: true),
                    data_do = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_wystwa_pk", x => x.id_wystwa);
                });

            migrationBuilder.CreateTable(
                name: "hod_zgody",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    utworzone = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    zmodyfikowany = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    imie = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    nazwisko = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    email = table.Column<string>(type: "varchar(512)", unicode: false, maxLength: 512, nullable: true),
                    ip = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    typ = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_zgody_pk", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "imp_przydomki",
                columns: table => new
                {
                    ID = table.Column<decimal>(type: "numeric(18,0)", nullable: false),
                    PRZYDOMEK = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    HODOWLA = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    PRZYNALEZNOSC = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "IMP_RASY3",
                columns: table => new
                {
                    ID = table.Column<decimal>(type: "numeric(18,0)", nullable: false),
                    NAZWA = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    GRUPA = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    is_fci = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: false),
                    nr_grupy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "klasa_lookup",
                columns: table => new
                {
                    KLASA_ID = table.Column<decimal>(type: "numeric(18,0)", nullable: false),
                    NAZWA = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OD_ILE_MIESIECY = table.Column<byte>(type: "tinyint", nullable: false),
                    DO_ILE_MIESIECY = table.Column<byte>(type: "tinyint", nullable: true),
                    TYP_OCENY = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "SlownikPlec",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SlownikPlec", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Operation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TableName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecordId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaim", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaim_AspNetRole_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleAspNetUser",
                columns: table => new
                {
                    RolesId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UsersId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleAspNetUser", x => new { x.RolesId, x.UsersId });
                    table.ForeignKey(
                        name: "FK_AspNetRoleAspNetUser_AspNetRole_RolesId",
                        column: x => x.RolesId,
                        principalTable: "AspNetRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetRoleAspNetUser_AspNetUser_UsersId",
                        column: x => x.UsersId,
                        principalTable: "AspNetUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaim", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaim_AspNetUser_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogin",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogin", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogin_AspNetUser_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserToken",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserToken", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserToken_AspNetUser_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserGroups",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGroups", x => new { x.UserId, x.GroupId });
                    table.ForeignKey(
                        name: "FK_UserGroups_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserGroups_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hod_hodowla_adres",
                columns: table => new
                {
                    id_zlaczenie_adres = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    hod_adres_id_adres = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    hod_hodowla_id_hodowli = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_hodowla_adres_pk", x => x.id_zlaczenie_adres);
                    table.ForeignKey(
                        name: "hod_hodowla_adres_hod_adres_fk",
                        column: x => x.hod_adres_id_adres,
                        principalTable: "hod_adres",
                        principalColumn: "id_adres");
                    table.ForeignKey(
                        name: "hod_hodowla_adres_hod_hodowla_fk",
                        column: x => x.hod_hodowla_id_hodowli,
                        principalTable: "hod_hodowla",
                        principalColumn: "id_hodowli");
                });

            migrationBuilder.CreateTable(
                name: "hod_usluga",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    czas_trwania = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    cena = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    waluta = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: true),
                    opis = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    dostepny_typ = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: true, defaultValue: "flexible"),
                    liczba_personelu = table.Column<decimal>(type: "numeric(28,0)", nullable: true, defaultValueSql: "('1')"),
                    hod_kategoria_uslugi_id = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_usluga_pk", x => x.id);
                    table.ForeignKey(
                        name: "hod_usluga_hod_kategoria_uslugi_fk",
                        column: x => x.hod_kategoria_uslugi_id,
                        principalTable: "hod_kategoria_uslugi",
                        principalColumn: "id_kat_uslugi",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "hod_adres_organizacja",
                columns: table => new
                {
                    hod_organizacje_id_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    hod_adres_id_adres = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "hod_adres_organizacja_hod_adres_fk",
                        column: x => x.hod_adres_id_adres,
                        principalTable: "hod_adres",
                        principalColumn: "id_adres");
                    table.ForeignKey(
                        name: "hod_adres_organizacja_hod_organizacje_fk",
                        column: x => x.hod_organizacje_id_organizacji,
                        principalTable: "hod_organizacje",
                        principalColumn: "id_organizacji");
                });

            migrationBuilder.CreateTable(
                name: "hod_stowarzyszenia",
                columns: table => new
                {
                    id_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_stowarzyszenia_pk", x => x.id_organizacji);
                    table.ForeignKey(
                        name: "hod_stowarzyszenia_hod_organizacje_fk",
                        column: x => x.id_organizacji,
                        principalTable: "hod_organizacje",
                        principalColumn: "id_organizacji");
                });

            migrationBuilder.CreateTable(
                name: "hod_adres_osoby",
                columns: table => new
                {
                    hod_osoby_id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    hod_adres_id_adres = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "hod_adres_osoby_hod_adres_fk",
                        column: x => x.hod_adres_id_adres,
                        principalTable: "hod_adres",
                        principalColumn: "id_adres");
                    table.ForeignKey(
                        name: "hod_adres_osoby_hod_osoby_fk",
                        column: x => x.hod_osoby_id_osoba,
                        principalTable: "hod_osoby",
                        principalColumn: "id_osoba");
                });

            migrationBuilder.CreateTable(
                name: "hod_uzytkownik",
                columns: table => new
                {
                    id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "hod_uzytkownik_hod_osoby_fk",
                        column: x => x.id_osoba,
                        principalTable: "hod_osoby",
                        principalColumn: "id_osoba");
                });

            migrationBuilder.CreateTable(
                name: "hod_weterynarz",
                columns: table => new
                {
                    id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    nr_pwz = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_weterynarz_pk", x => x.id_osoba);
                    table.ForeignKey(
                        name: "hod_weterynarz_hod_osoby_fk",
                        column: x => x.id_osoba,
                        principalTable: "hod_osoby",
                        principalColumn: "id_osoba");
                });

            migrationBuilder.CreateTable(
                name: "hod_wlasciciel",
                columns: table => new
                {
                    id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_wlasciciel_pk", x => x.id_osoba);
                    table.ForeignKey(
                        name: "hod_wlasciciel_hod_osoby_fk",
                        column: x => x.id_osoba,
                        principalTable: "hod_osoby",
                        principalColumn: "id_osoba");
                });

            migrationBuilder.CreateTable(
                name: "hod_pies",
                columns: table => new
                {
                    id_psa = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwa = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    data_urodzenia = table.Column<DateOnly>(type: "date", nullable: true),
                    masc = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    nr_rodowodu = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    rej_oddzialowa = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    hod_pies_id_psa = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    hod_pies_id_psa2 = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    hod_hodowla_id_hodowli = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    plecDONOTUSE = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    typ_okrywy_wlosowej = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    rodzaj_mikroczipu = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    numer_mikroczipu = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    data_wszczepienia = table.Column<DateOnly>(type: "date", nullable: true),
                    umiejscowienie = table.Column<string>(type: "varchar(120)", unicode: false, maxLength: 120, nullable: true),
                    numer_tatuazu = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true),
                    data_tatuazu = table.Column<DateOnly>(type: "date", nullable: true),
                    hod_rasy_id_rasy = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_pies_pk", x => x.id_psa);
                    table.ForeignKey(
                        name: "hod_pies_hod_hodowla_fk",
                        column: x => x.hod_hodowla_id_hodowli,
                        principalTable: "hod_hodowla",
                        principalColumn: "id_hodowli");
                    table.ForeignKey(
                        name: "hod_pies_hod_pies_fk",
                        column: x => x.hod_pies_id_psa,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                    table.ForeignKey(
                        name: "hod_pies_hod_pies_fkv1",
                        column: x => x.hod_pies_id_psa2,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                    table.ForeignKey(
                        name: "hod_pies_hod_rasy_fk",
                        column: x => x.hod_rasy_id_rasy,
                        principalTable: "hod_rasy",
                        principalColumn: "ID_RASY");
                });

            migrationBuilder.CreateTable(
                name: "hod_users",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    imie = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    nazwisko = table.Column<string>(type: "varchar(512)", unicode: false, maxLength: 512, nullable: true),
                    email = table.Column<string>(type: "varchar(512)", unicode: false, maxLength: 512, nullable: true),
                    komorka = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: true),
                    telefon = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: true),
                    adres = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    miasto = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    wojewodztwo = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: true),
                    kod_pocztowy = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: true),
                    uwagi = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    hod_role_id = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    id1 = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_users_pk", x => x.id);
                    table.ForeignKey(
                        name: "hod_users_hod_role_fk",
                        column: x => x.hod_role_id,
                        principalTable: "hod_role",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "osoba",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazwisko = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    plec_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_osoba", x => x.id);
                    table.ForeignKey(
                        name: "FK_osoba_SlownikPlec_plec_id",
                        column: x => x.plec_id,
                        principalTable: "SlownikPlec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hod_oddzial",
                columns: table => new
                {
                    id_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    hod_stowarzyszenia_id_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_oddzial_pk", x => x.id_organizacji);
                    table.ForeignKey(
                        name: "hod_oddzial_hod_stowarzyszenia_fk",
                        column: x => x.id_organizacji,
                        principalTable: "hod_stowarzyszenia",
                        principalColumn: "id_organizacji");
                    table.ForeignKey(
                        name: "hod_oddzial_hod_stowarzyszenia_fkv1",
                        column: x => x.hod_stowarzyszenia_id_organizacji,
                        principalTable: "hod_stowarzyszenia",
                        principalColumn: "id_organizacji");
                });

            migrationBuilder.CreateTable(
                name: "hod_oragan_organizacji",
                columns: table => new
                {
                    hod_oragan_organizacji_ID = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    funkcja = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    data_od = table.Column<DateOnly>(type: "date", nullable: true),
                    data_do = table.Column<DateOnly>(type: "date", nullable: true),
                    typ_organu = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    hod_stowarzyszenia_Id_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    hod_Osoby_Id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_organ_organizacji_pk", x => x.hod_oragan_organizacji_ID);
                    table.ForeignKey(
                        name: "hod_oragan_organizacji_hod_osoby_fk",
                        column: x => x.hod_Osoby_Id_osoba,
                        principalTable: "hod_osoby",
                        principalColumn: "id_osoba");
                    table.ForeignKey(
                        name: "hod_oragan_organizacji_hod_stowarzyszenia_fk",
                        column: x => x.hod_stowarzyszenia_Id_organizacji,
                        principalTable: "hod_stowarzyszenia",
                        principalColumn: "id_organizacji");
                });

            migrationBuilder.CreateTable(
                name: "hod_sedziowie",
                columns: table => new
                {
                    id_sedzia = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    hod_stowarzyszenia_id_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_sedziowie_pk", x => x.id_sedzia);
                    table.ForeignKey(
                        name: "hod_sedziowie_hod_osoby_fk",
                        column: x => x.id_osoba,
                        principalTable: "hod_osoby",
                        principalColumn: "id_osoba");
                    table.ForeignKey(
                        name: "hod_sedziowie_hod_stowarzyszenia_fk",
                        column: x => x.hod_stowarzyszenia_id_organizacji,
                        principalTable: "hod_stowarzyszenia",
                        principalColumn: "id_organizacji");
                });

            migrationBuilder.CreateTable(
                name: "hod_weterynarzmaspecjalizje",
                columns: table => new
                {
                    hod_weterynarz_id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    hod_specjalizacja_id_specjalizacja = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("weterynarzmaspecjalizje_pk", x => new { x.hod_weterynarz_id_osoba, x.hod_specjalizacja_id_specjalizacja });
                    table.ForeignKey(
                        name: "weterynarzmaspecjalizje_hod_specjalizacja_fk",
                        column: x => x.hod_specjalizacja_id_specjalizacja,
                        principalTable: "hod_specjalizacja",
                        principalColumn: "id_specjalizacja");
                    table.ForeignKey(
                        name: "weterynarzmaspecjalizje_hod_weterynarz_fk",
                        column: x => x.hod_weterynarz_id_osoba,
                        principalTable: "hod_weterynarz",
                        principalColumn: "id_osoba");
                });

            migrationBuilder.CreateTable(
                name: "hod_alergie",
                columns: table => new
                {
                    id_alergie = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    substancja = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    data_wykrycia = table.Column<DateOnly>(type: "date", nullable: true),
                    leczenie = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    HOD_PIES_ID_PSA = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    HOD_WETERYNARZ_Id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_alergie_pk", x => x.id_alergie);
                    table.ForeignKey(
                        name: "hod_alergie_hod_pies_fk",
                        column: x => x.HOD_PIES_ID_PSA,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                    table.ForeignKey(
                        name: "hod_alergie_hod_weterynarz_fk",
                        column: x => x.HOD_WETERYNARZ_Id_osoba,
                        principalTable: "hod_weterynarz",
                        principalColumn: "id_osoba");
                });

            migrationBuilder.CreateTable(
                name: "hod_badania",
                columns: table => new
                {
                    id_badania = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HOD_WETERYNARZ_Id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    hod_pies_id_psa = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    wyniki = table.Column<byte[]>(type: "image", nullable: true),
                    wyniki_xml = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_badania_pk", x => new { x.id_badania, x.HOD_WETERYNARZ_Id_osoba });
                    table.ForeignKey(
                        name: "hod_badania_hod_pies_fk",
                        column: x => x.hod_pies_id_psa,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                    table.ForeignKey(
                        name: "hod_badania_hod_weterynarz_fk",
                        column: x => x.HOD_WETERYNARZ_Id_osoba,
                        principalTable: "hod_weterynarz",
                        principalColumn: "id_osoba");
                });

            migrationBuilder.CreateTable(
                name: "hod_choroby",
                columns: table => new
                {
                    id_choroby = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HOD_WETERYNARZ_Id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    data_rozpoznania = table.Column<DateOnly>(type: "date", nullable: true),
                    rozpoznanie = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    LECZENIE = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    HOD_PIES_ID_PSA = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_choroby_pk", x => new { x.id_choroby, x.HOD_WETERYNARZ_Id_osoba });
                    table.ForeignKey(
                        name: "hod_choroby_hod_pies_fk",
                        column: x => x.HOD_PIES_ID_PSA,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                    table.ForeignKey(
                        name: "hod_choroby_hod_weterynarz_fk",
                        column: x => x.HOD_WETERYNARZ_Id_osoba,
                        principalTable: "hod_weterynarz",
                        principalColumn: "id_osoba");
                });

            migrationBuilder.CreateTable(
                name: "hod_katalog_wystawy",
                columns: table => new
                {
                    hod_katalog_wystawy_id = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_KATALOG = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    NR_KATALOGOWY = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    LOKATA = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    HOD_PIES_ID_PSA = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    HOD_WYSTWA_ID_WYSTWA = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    hod_Ring_id_ringu = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    klasa_id = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_katalog_wystawy_pk", x => x.hod_katalog_wystawy_id);
                    table.ForeignKey(
                        name: "FK_hod_katalog_wystawy_hod_klasa",
                        column: x => x.klasa_id,
                        principalTable: "hod_klasa",
                        principalColumn: "KLASA_ID");
                    table.ForeignKey(
                        name: "hod_katalog_wystawy_hod_pies_fk",
                        column: x => x.HOD_PIES_ID_PSA,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                    table.ForeignKey(
                        name: "hod_katalog_wystawy_hod_ring_fk",
                        column: x => x.hod_Ring_id_ringu,
                        principalTable: "hod_ring",
                        principalColumn: "id_ringu");
                    table.ForeignKey(
                        name: "hod_katalog_wystawy_hod_wystwa_fk",
                        column: x => x.HOD_WYSTWA_ID_WYSTWA,
                        principalTable: "hod_wystwa",
                        principalColumn: "id_wystwa");
                });

            migrationBuilder.CreateTable(
                name: "hod_krycie",
                columns: table => new
                {
                    id_krycie = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    hod_pies_id_psa = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    data = table.Column<DateOnly>(type: "date", nullable: true),
                    hod_pies_id_psa1 = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_krycie_pk", x => x.id_krycie);
                    table.ForeignKey(
                        name: "hod_krycie_hod_pies_fk",
                        column: x => x.hod_pies_id_psa,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                    table.ForeignKey(
                        name: "hod_krycie_hod_pies_fkv1",
                        column: x => x.hod_pies_id_psa1,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                });

            migrationBuilder.CreateTable(
                name: "hod_rozrod",
                columns: table => new
                {
                    id_rozrod = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    perwsza_cieczka = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    hod_pies_id_psa = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_rozrod_pk", x => x.id_rozrod);
                    table.ForeignKey(
                        name: "hod_rozrod_hod_pies_fk",
                        column: x => x.hod_pies_id_psa,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                });

            migrationBuilder.CreateTable(
                name: "hod_wlasciciel_pies",
                columns: table => new
                {
                    id_wlasciciel_pies = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    udzial = table.Column<decimal>(type: "numeric(28,0)", nullable: true, defaultValue: 50m),
                    hod_pies_id_psa = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    hod_wlasciciel_id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_wlasciciel_pies_pk", x => x.id_wlasciciel_pies);
                    table.ForeignKey(
                        name: "hod_wlasciciel_pies_hod_pies_fk",
                        column: x => x.hod_pies_id_psa,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                    table.ForeignKey(
                        name: "hod_wlasciciel_pies_hod_wlasciciel_fk",
                        column: x => x.hod_wlasciciel_id_osoba,
                        principalTable: "hod_wlasciciel",
                        principalColumn: "id_osoba");
                });

            migrationBuilder.CreateTable(
                name: "hod_zabiegi",
                columns: table => new
                {
                    id_zabieg = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    data_zabiegu = table.Column<DateOnly>(type: "date", nullable: true),
                    wymagana_data_nastepnego = table.Column<DateOnly>(type: "date", nullable: true),
                    rodzaj_zabiegu = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true, defaultValue: "Szczepienie"),
                    uwagi = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    hod_pies_id_psa = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    kod_kreskowy = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_zabiegi_pk", x => x.id_zabieg);
                    table.ForeignKey(
                        name: "hod_zabiegi_hod_pies_fk",
                        column: x => x.hod_pies_id_psa,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                });

            migrationBuilder.CreateTable(
                name: "hod_zapobieganie_ciazy",
                columns: table => new
                {
                    id_zapobieganie = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    data_wykonania = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    rodzaj = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    nazwa = table.Column<string>(type: "varchar(120)", unicode: false, maxLength: 120, nullable: true),
                    opis = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    hod_pies_id_psa = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_zapobieganie_ciazy_pk", x => x.id_zapobieganie);
                    table.ForeignKey(
                        name: "hod_zapobieganie_ciazy_hod_pies_fk",
                        column: x => x.hod_pies_id_psa,
                        principalTable: "hod_pies",
                        principalColumn: "id_psa");
                });

            migrationBuilder.CreateTable(
                name: "hod_dostwca_uslug",
                columns: table => new
                {
                    hod_users_id = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    hod_usluga_id = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_dostwca_uslug_pk", x => new { x.hod_users_id, x.hod_usluga_id });
                    table.ForeignKey(
                        name: "hod_dostwca_uslug_hod_users_fk",
                        column: x => x.hod_users_id,
                        principalTable: "hod_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "hod_dostwca_uslug_hod_usluga_fk",
                        column: x => x.hod_usluga_id,
                        principalTable: "hod_usluga",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hod_sekretarz_dostawca",
                columns: table => new
                {
                    hod_users_id2 = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    hod_users_id = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "hod_sekretarz_dostawca_hod_users_fk",
                        column: x => x.hod_users_id,
                        principalTable: "hod_users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "hod_sekretarz_dostawca_hod_users_fkv1",
                        column: x => x.hod_users_id2,
                        principalTable: "hod_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hod_spotkanie",
                columns: table => new
                {
                    id = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    data_umowienia = table.Column<DateTime>(type: "datetime", nullable: true),
                    poczatek_spotkania = table.Column<DateTime>(type: "datetime", nullable: true),
                    koniec_spotkania = table.Column<DateTime>(type: "datetime", nullable: true),
                    uwagi = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    hash1 = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    jest_niedostepny = table.Column<decimal>(type: "numeric(3,0)", nullable: true, defaultValueSql: "('0')"),
                    hod_users_id = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    hod_users_id2 = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    hod_usluga_id = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    id_google_calendar = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_spotkanie_pk", x => x.id);
                    table.ForeignKey(
                        name: "hod_spotkanie_hod_users_fk",
                        column: x => x.hod_users_id,
                        principalTable: "hod_users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "hod_spotkanie_hod_users_fkv1",
                        column: x => x.hod_users_id2,
                        principalTable: "hod_users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "hod_spotkanie_hod_usluga_fk",
                        column: x => x.hod_usluga_id,
                        principalTable: "hod_usluga",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hod_ustawienia_uzytkownika",
                columns: table => new
                {
                    hod_users_id = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    nazwauzytkownika = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: true),
                    haslo = table.Column<string>(type: "varchar(512)", unicode: false, maxLength: 512, nullable: true),
                    salt = table.Column<string>(type: "varchar(512)", unicode: false, maxLength: 512, nullable: true),
                    plan_pracy = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    notifications = table.Column<decimal>(type: "numeric(3,0)", nullable: true, defaultValueSql: "('0')"),
                    google_sync = table.Column<decimal>(type: "numeric(3,0)", nullable: true, defaultValueSql: "('0')"),
                    google_token = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    google_calendar = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: true),
                    sync_past_days = table.Column<decimal>(type: "numeric(28,0)", nullable: true, defaultValueSql: "('5')"),
                    sync_future_days = table.Column<decimal>(type: "numeric(28,0)", nullable: true, defaultValueSql: "('5')"),
                    calendar_view = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: true, defaultValue: "default")
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_ustawienia_uzytkownika_pk", x => x.hod_users_id);
                    table.ForeignKey(
                        name: "hod_ustawienia_uzytkownika_hod_users_fk",
                        column: x => x.hod_users_id,
                        principalTable: "hod_users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "hod_klub",
                columns: table => new
                {
                    id_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    hod_oddzial_id_organizacji = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_klub_pk", x => x.id_organizacji);
                    table.ForeignKey(
                        name: "hod_klub_hod_oddzial_fk",
                        column: x => x.hod_oddzial_id_organizacji,
                        principalTable: "hod_oddzial",
                        principalColumn: "id_organizacji");
                    table.ForeignKey(
                        name: "hod_klub_hod_organizacje_fk",
                        column: x => x.id_organizacji,
                        principalTable: "hod_organizacje",
                        principalColumn: "id_organizacji");
                });

            migrationBuilder.CreateTable(
                name: "hod_uprawnienia",
                columns: table => new
                {
                    id_uprawnienia = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_rasa = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    ranga = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    hod_sedziowie_Id_sedzia = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_uprawnienia_pk", x => x.id_uprawnienia);
                    table.ForeignKey(
                        name: "FK_hod_uprawnienia_hod_sedziowie",
                        column: x => x.hod_sedziowie_Id_sedzia,
                        principalTable: "hod_sedziowie",
                        principalColumn: "id_sedzia");
                });

            migrationBuilder.CreateTable(
                name: "hod_ocena",
                columns: table => new
                {
                    id_oceny = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_katalog = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    id_sedziego = table.Column<decimal>(type: "numeric(28,0)", nullable: true, comment: "Jesli jest to oficjalna ocena to id jest przepisane z katalogu"),
                    co_oceniamy = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ocena_punktowa = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    ocena = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    oficjalna = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true, comment: "Cxy to jest oficjalna ocena czy jest zabawa widzów"),
                    KAT_KAT_WYSTAWY_ID = table.Column<decimal>(type: "numeric(28,0)", nullable: false),
                    uzasadnienie = table.Column<string>(type: "varchar(1000)", unicode: false, maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_ocena_pk", x => x.id_oceny);
                    table.ForeignKey(
                        name: "FK_hod_ocena_hod_sedziowie",
                        column: x => x.id_sedziego,
                        principalTable: "hod_sedziowie",
                        principalColumn: "id_sedzia");
                    table.ForeignKey(
                        name: "hod_ocena_hod_katalog_wystawy_fk",
                        column: x => x.KAT_KAT_WYSTAWY_ID,
                        principalTable: "hod_katalog_wystawy",
                        principalColumn: "hod_katalog_wystawy_id");
                });

            migrationBuilder.CreateTable(
                name: "hod_otrzymane_tytuly",
                columns: table => new
                {
                    id_otrzymane = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    data_otrzymania = table.Column<DateOnly>(type: "date", nullable: true),
                    hod_tytuly_id_tytulu = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    hod_katalog_wystawy_id_katalog = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    sedzia = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    hod_katalog_wystawy_hod_ring_id_ringu = table.Column<decimal>(type: "numeric(28,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_otrzymane_tytuly_pk", x => x.id_otrzymane);
                    table.ForeignKey(
                        name: "hod_otrzymane_tytuly_hod_katalog_wystawy_fk",
                        column: x => x.hod_katalog_wystawy_id_katalog,
                        principalTable: "hod_katalog_wystawy",
                        principalColumn: "hod_katalog_wystawy_id");
                    table.ForeignKey(
                        name: "hod_otrzymane_tytuly_hod_tytuly_fk",
                        column: x => x.hod_tytuly_id_tytulu,
                        principalTable: "hod_tytuly",
                        principalColumn: "id_tytulu");
                });

            migrationBuilder.CreateTable(
                name: "hod_miot",
                columns: table => new
                {
                    id_miot = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    hod_krycie_id_krycie = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    data_porodu = table.Column<DateOnly>(type: "date", nullable: true),
                    wielkosc_miotu_suki = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    wielkosc_miotu_psy = table.Column<decimal>(type: "numeric(28,0)", nullable: true),
                    uwagi = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    HOD_WETERYNARZ_Id_osoba = table.Column<decimal>(type: "numeric(28,0)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("hod_miot_pk", x => x.id_miot);
                    table.ForeignKey(
                        name: "hod_miot_hod_krycie_fk",
                        column: x => x.hod_krycie_id_krycie,
                        principalTable: "hod_krycie",
                        principalColumn: "id_krycie");
                    table.ForeignKey(
                        name: "hod_miot_hod_weterynarz_fk",
                        column: x => x.HOD_WETERYNARZ_Id_osoba,
                        principalTable: "hod_weterynarz",
                        principalColumn: "id_osoba");
                });

            migrationBuilder.InsertData(
                table: "SlownikPlec",
                columns: new[] { "Id", "Nazwa" },
                values: new object[,]
                {
                    { 1, "Mężczyzna" },
                    { 2, "Kobieta" },
                    { 3, "Inna" }
                });

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRole",
                column: "NormalizedName",
                unique: true,
                filter: "([NormalizedName] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleAspNetUser_UsersId",
                table: "AspNetRoleAspNetUser",
                column: "UsersId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaim",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaim",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogin",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "hod_adres_organizacja_hod_organizacje_id_organizacji_hod_adres_id_adres_un",
                table: "hod_adres_organizacja",
                columns: new[] { "hod_organizacje_id_organizacji", "hod_adres_id_adres" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hod_adres_organizacja_hod_adres_id_adres",
                table: "hod_adres_organizacja",
                column: "hod_adres_id_adres");

            migrationBuilder.CreateIndex(
                name: "IX_hod_adres_osoby_hod_adres_id_adres",
                table: "hod_adres_osoby",
                column: "hod_adres_id_adres");

            migrationBuilder.CreateIndex(
                name: "IX_hod_adres_osoby_hod_osoby_id_osoba",
                table: "hod_adres_osoby",
                column: "hod_osoby_id_osoba");

            migrationBuilder.CreateIndex(
                name: "IX_hod_alergie_HOD_PIES_ID_PSA",
                table: "hod_alergie",
                column: "HOD_PIES_ID_PSA");

            migrationBuilder.CreateIndex(
                name: "IX_hod_alergie_HOD_WETERYNARZ_Id_osoba",
                table: "hod_alergie",
                column: "HOD_WETERYNARZ_Id_osoba");

            migrationBuilder.CreateIndex(
                name: "IX_hod_badania_hod_pies_id_psa",
                table: "hod_badania",
                column: "hod_pies_id_psa");

            migrationBuilder.CreateIndex(
                name: "IX_hod_badania_HOD_WETERYNARZ_Id_osoba",
                table: "hod_badania",
                column: "HOD_WETERYNARZ_Id_osoba");

            migrationBuilder.CreateIndex(
                name: "IX_hod_choroby_HOD_PIES_ID_PSA",
                table: "hod_choroby",
                column: "HOD_PIES_ID_PSA");

            migrationBuilder.CreateIndex(
                name: "IX_hod_choroby_HOD_WETERYNARZ_Id_osoba",
                table: "hod_choroby",
                column: "HOD_WETERYNARZ_Id_osoba");

            migrationBuilder.CreateIndex(
                name: "IX_hod_dostwca_uslug_hod_usluga_id",
                table: "hod_dostwca_uslug",
                column: "hod_usluga_id");

            migrationBuilder.CreateIndex(
                name: "IX_hod_hodowla_adres_hod_adres_id_adres",
                table: "hod_hodowla_adres",
                column: "hod_adres_id_adres");

            migrationBuilder.CreateIndex(
                name: "IX_hod_hodowla_adres_hod_hodowla_id_hodowli",
                table: "hod_hodowla_adres",
                column: "hod_hodowla_id_hodowli");

            migrationBuilder.CreateIndex(
                name: "hod_katalog_wystawy_id_katalog_hod_ring_id_ringu_un",
                table: "hod_katalog_wystawy",
                columns: new[] { "ID_KATALOG", "hod_Ring_id_ringu" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hod_katalog_wystawy_HOD_PIES_ID_PSA",
                table: "hod_katalog_wystawy",
                column: "HOD_PIES_ID_PSA");

            migrationBuilder.CreateIndex(
                name: "IX_hod_katalog_wystawy_hod_Ring_id_ringu",
                table: "hod_katalog_wystawy",
                column: "hod_Ring_id_ringu");

            migrationBuilder.CreateIndex(
                name: "IX_hod_katalog_wystawy_HOD_WYSTWA_ID_WYSTWA",
                table: "hod_katalog_wystawy",
                column: "HOD_WYSTWA_ID_WYSTWA");

            migrationBuilder.CreateIndex(
                name: "IX_hod_katalog_wystawy_klasa_id",
                table: "hod_katalog_wystawy",
                column: "klasa_id");

            migrationBuilder.CreateIndex(
                name: "IX_hod_klub_hod_oddzial_id_organizacji",
                table: "hod_klub",
                column: "hod_oddzial_id_organizacji");

            migrationBuilder.CreateIndex(
                name: "IX_hod_krycie_hod_pies_id_psa",
                table: "hod_krycie",
                column: "hod_pies_id_psa");

            migrationBuilder.CreateIndex(
                name: "IX_hod_krycie_hod_pies_id_psa1",
                table: "hod_krycie",
                column: "hod_pies_id_psa1");

            migrationBuilder.CreateIndex(
                name: "IX_hod_miot_hod_krycie_id_krycie",
                table: "hod_miot",
                column: "hod_krycie_id_krycie");

            migrationBuilder.CreateIndex(
                name: "IX_hod_miot_HOD_WETERYNARZ_Id_osoba",
                table: "hod_miot",
                column: "HOD_WETERYNARZ_Id_osoba");

            migrationBuilder.CreateIndex(
                name: "IX_hod_ocena_id_sedziego",
                table: "hod_ocena",
                column: "id_sedziego");

            migrationBuilder.CreateIndex(
                name: "IX_hod_ocena_KAT_KAT_WYSTAWY_ID",
                table: "hod_ocena",
                column: "KAT_KAT_WYSTAWY_ID");

            migrationBuilder.CreateIndex(
                name: "IX_hod_oddzial_hod_stowarzyszenia_id_organizacji",
                table: "hod_oddzial",
                column: "hod_stowarzyszenia_id_organizacji");

            migrationBuilder.CreateIndex(
                name: "hod_oragan_organizacji_hod_stowarzyszenia_id_organizacji_un",
                table: "hod_oragan_organizacji",
                column: "hod_stowarzyszenia_Id_organizacji",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hod_oragan_organizacji_hod_Osoby_Id_osoba",
                table: "hod_oragan_organizacji",
                column: "hod_Osoby_Id_osoba");

            migrationBuilder.CreateIndex(
                name: "IX_hod_otrzymane_tytuly_hod_katalog_wystawy_id_katalog",
                table: "hod_otrzymane_tytuly",
                column: "hod_katalog_wystawy_id_katalog");

            migrationBuilder.CreateIndex(
                name: "IX_hod_otrzymane_tytuly_hod_tytuly_id_tytulu",
                table: "hod_otrzymane_tytuly",
                column: "hod_tytuly_id_tytulu");

            migrationBuilder.CreateIndex(
                name: "IX_hod_pies_hod_hodowla_id_hodowli",
                table: "hod_pies",
                column: "hod_hodowla_id_hodowli");

            migrationBuilder.CreateIndex(
                name: "IX_hod_pies_hod_pies_id_psa",
                table: "hod_pies",
                column: "hod_pies_id_psa");

            migrationBuilder.CreateIndex(
                name: "IX_hod_pies_hod_pies_id_psa2",
                table: "hod_pies",
                column: "hod_pies_id_psa2");

            migrationBuilder.CreateIndex(
                name: "IX_hod_pies_hod_rasy_id_rasy",
                table: "hod_pies",
                column: "hod_rasy_id_rasy");

            migrationBuilder.CreateIndex(
                name: "hod_rasy_id_rasy_un",
                table: "hod_rasy",
                column: "ID_RASY",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hod_rozrod_hod_pies_id_psa",
                table: "hod_rozrod",
                column: "hod_pies_id_psa");

            migrationBuilder.CreateIndex(
                name: "IX_hod_sedziowie_hod_stowarzyszenia_id_organizacji",
                table: "hod_sedziowie",
                column: "hod_stowarzyszenia_id_organizacji");

            migrationBuilder.CreateIndex(
                name: "IX_hod_sedziowie_id_osoba",
                table: "hod_sedziowie",
                column: "id_osoba");

            migrationBuilder.CreateIndex(
                name: "IX_hod_sekretarz_dostawca_hod_users_id",
                table: "hod_sekretarz_dostawca",
                column: "hod_users_id");

            migrationBuilder.CreateIndex(
                name: "IX_hod_sekretarz_dostawca_hod_users_id2",
                table: "hod_sekretarz_dostawca",
                column: "hod_users_id2");

            migrationBuilder.CreateIndex(
                name: "IX_hod_spotkanie_hod_users_id",
                table: "hod_spotkanie",
                column: "hod_users_id");

            migrationBuilder.CreateIndex(
                name: "IX_hod_spotkanie_hod_users_id2",
                table: "hod_spotkanie",
                column: "hod_users_id2");

            migrationBuilder.CreateIndex(
                name: "IX_hod_spotkanie_hod_usluga_id",
                table: "hod_spotkanie",
                column: "hod_usluga_id");

            migrationBuilder.CreateIndex(
                name: "IX_hod_uprawnienia_hod_sedziowie_Id_sedzia",
                table: "hod_uprawnienia",
                column: "hod_sedziowie_Id_sedzia");

            migrationBuilder.CreateIndex(
                name: "IX_hod_users_hod_role_id",
                table: "hod_users",
                column: "hod_role_id");

            migrationBuilder.CreateIndex(
                name: "IX_hod_usluga_hod_kategoria_uslugi_id",
                table: "hod_usluga",
                column: "hod_kategoria_uslugi_id");

            migrationBuilder.CreateIndex(
                name: "hod_uzytkownik_id_osoba_un",
                table: "hod_uzytkownik",
                column: "id_osoba",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hod_weterynarzmaspecjalizje_hod_specjalizacja_id_specjalizacja",
                table: "hod_weterynarzmaspecjalizje",
                column: "hod_specjalizacja_id_specjalizacja");

            migrationBuilder.CreateIndex(
                name: "IX_hod_wlasciciel_pies_hod_pies_id_psa",
                table: "hod_wlasciciel_pies",
                column: "hod_pies_id_psa");

            migrationBuilder.CreateIndex(
                name: "IX_hod_wlasciciel_pies_hod_wlasciciel_id_osoba",
                table: "hod_wlasciciel_pies",
                column: "hod_wlasciciel_id_osoba");

            migrationBuilder.CreateIndex(
                name: "IX_hod_zabiegi_hod_pies_id_psa",
                table: "hod_zabiegi",
                column: "hod_pies_id_psa");

            migrationBuilder.CreateIndex(
                name: "IX_hod_zapobieganie_ciazy_hod_pies_id_psa",
                table: "hod_zapobieganie_ciazy",
                column: "hod_pies_id_psa");

            migrationBuilder.CreateIndex(
                name: "IX_osoba_plec_id",
                table: "osoba",
                column: "plec_id");

            migrationBuilder.CreateIndex(
                name: "IX_UserGroups_GroupId",
                table: "UserGroups",
                column: "GroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleAspNetUser");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaim");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaim");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogin");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserToken");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "hod_adres_organizacja");

            migrationBuilder.DropTable(
                name: "hod_adres_osoby");

            migrationBuilder.DropTable(
                name: "hod_alergie");

            migrationBuilder.DropTable(
                name: "hod_badania");

            migrationBuilder.DropTable(
                name: "hod_choroby");

            migrationBuilder.DropTable(
                name: "hod_dostwca_uslug");

            migrationBuilder.DropTable(
                name: "hod_hodowla_adres");

            migrationBuilder.DropTable(
                name: "hod_klub");

            migrationBuilder.DropTable(
                name: "hod_miot");

            migrationBuilder.DropTable(
                name: "hod_ocena");

            migrationBuilder.DropTable(
                name: "hod_oragan_organizacji");

            migrationBuilder.DropTable(
                name: "hod_otrzymane_tytuly");

            migrationBuilder.DropTable(
                name: "hod_plec");

            migrationBuilder.DropTable(
                name: "hod_rozrod");

            migrationBuilder.DropTable(
                name: "hod_sekretarz_dostawca");

            migrationBuilder.DropTable(
                name: "hod_spotkanie");

            migrationBuilder.DropTable(
                name: "hod_uprawnienia");

            migrationBuilder.DropTable(
                name: "hod_ustawienia");

            migrationBuilder.DropTable(
                name: "hod_ustawienia_uzytkownika");

            migrationBuilder.DropTable(
                name: "hod_uzytkownik");

            migrationBuilder.DropTable(
                name: "hod_wersja");

            migrationBuilder.DropTable(
                name: "hod_weterynarzmaspecjalizje");

            migrationBuilder.DropTable(
                name: "hod_wlasciciel_pies");

            migrationBuilder.DropTable(
                name: "hod_zabiegi");

            migrationBuilder.DropTable(
                name: "hod_zapobieganie_ciazy");

            migrationBuilder.DropTable(
                name: "hod_zgody");

            migrationBuilder.DropTable(
                name: "imp_przydomki");

            migrationBuilder.DropTable(
                name: "IMP_RASY3");

            migrationBuilder.DropTable(
                name: "klasa_lookup");

            migrationBuilder.DropTable(
                name: "osoba");

            migrationBuilder.DropTable(
                name: "UserGroups");

            migrationBuilder.DropTable(
                name: "UserLogs");

            migrationBuilder.DropTable(
                name: "AspNetRole");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUser");

            migrationBuilder.DropTable(
                name: "hod_adres");

            migrationBuilder.DropTable(
                name: "hod_oddzial");

            migrationBuilder.DropTable(
                name: "hod_krycie");

            migrationBuilder.DropTable(
                name: "hod_katalog_wystawy");

            migrationBuilder.DropTable(
                name: "hod_tytuly");

            migrationBuilder.DropTable(
                name: "hod_usluga");

            migrationBuilder.DropTable(
                name: "hod_sedziowie");

            migrationBuilder.DropTable(
                name: "hod_users");

            migrationBuilder.DropTable(
                name: "hod_specjalizacja");

            migrationBuilder.DropTable(
                name: "hod_weterynarz");

            migrationBuilder.DropTable(
                name: "hod_wlasciciel");

            migrationBuilder.DropTable(
                name: "SlownikPlec");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "hod_klasa");

            migrationBuilder.DropTable(
                name: "hod_pies");

            migrationBuilder.DropTable(
                name: "hod_ring");

            migrationBuilder.DropTable(
                name: "hod_wystwa");

            migrationBuilder.DropTable(
                name: "hod_kategoria_uslugi");

            migrationBuilder.DropTable(
                name: "hod_stowarzyszenia");

            migrationBuilder.DropTable(
                name: "hod_role");

            migrationBuilder.DropTable(
                name: "hod_osoby");

            migrationBuilder.DropTable(
                name: "hod_hodowla");

            migrationBuilder.DropTable(
                name: "hod_rasy");

            migrationBuilder.DropTable(
                name: "hod_organizacje");
        }
    }
}
