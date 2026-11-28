using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proyectoRankin.Migrations
{
    /// <inheritdoc />
    public partial class TablasRanking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Heroes",
                columns: table => new
                {
                    IdHeroe = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreHeroe = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RolClase = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Heroes", x => x.IdHeroe);
                });

            migrationBuilder.CreateTable(
                name: "Jugadores",
                columns: table => new
                {
                    IdJugador = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameTag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rango = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UltimaSincronizacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdHeroePrincipal = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Jugadores", x => x.IdJugador);
                    table.ForeignKey(
                        name: "FK_Jugadores_Heroes_IdHeroePrincipal",
                        column: x => x.IdHeroePrincipal,
                        principalTable: "Heroes",
                        principalColumn: "IdHeroe");
                });

            migrationBuilder.CreateTable(
                name: "EstadisticasJugadores",
                columns: table => new
                {
                    IdEstadistica = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdJugador = table.Column<int>(type: "int", nullable: false),
                    Kills = table.Column<int>(type: "int", nullable: false),
                    Deaths = table.Column<int>(type: "int", nullable: false),
                    KdRatio = table.Column<double>(type: "float", nullable: false),
                    HorasJugadas = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadisticasJugadores", x => x.IdEstadistica);
                    table.ForeignKey(
                        name: "FK_EstadisticasJugadores_Jugadores_IdJugador",
                        column: x => x.IdJugador,
                        principalTable: "Jugadores",
                        principalColumn: "IdJugador",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EstadisticasJugadores_IdJugador",
                table: "EstadisticasJugadores",
                column: "IdJugador",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Jugadores_IdHeroePrincipal",
                table: "Jugadores",
                column: "IdHeroePrincipal");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EstadisticasJugadores");

            migrationBuilder.DropTable(
                name: "Jugadores");

            migrationBuilder.DropTable(
                name: "Heroes");
        }
    }
}
