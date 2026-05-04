using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConfiguracionTasaRetorno",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TasaMinimaRetorno = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    TasaMaximaRetorno = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracionTasaRetorno", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Macroindicadores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreMacroindicador = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Peso = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: false),
                    EsMejorMasAlto = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Macroindicadores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Paises",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombrePais = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CodigoIso = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paises", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MacroindicadoresSimulacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MacroindicadorId = table.Column<int>(type: "int", nullable: false),
                    PesoSimulacion = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MacroindicadoresSimulacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MacroindicadoresSimulacion_Macroindicadores_MacroindicadorId",
                        column: x => x.MacroindicadorId,
                        principalTable: "Macroindicadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IndicadoresPorPais",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaisId = table.Column<int>(type: "int", nullable: false),
                    MacroindicadorId = table.Column<int>(type: "int", nullable: false),
                    ValorIndicador = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Anio = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndicadoresPorPais", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IndicadoresPorPais_Macroindicadores_MacroindicadorId",
                        column: x => x.MacroindicadorId,
                        principalTable: "Macroindicadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IndicadoresPorPais_Paises_PaisId",
                        column: x => x.PaisId,
                        principalTable: "Paises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IndicadoresPorPais_MacroindicadorId",
                table: "IndicadoresPorPais",
                column: "MacroindicadorId");

            migrationBuilder.CreateIndex(
                name: "IX_IndicadoresPorPais_PaisId_MacroindicadorId_Anio",
                table: "IndicadoresPorPais",
                columns: new[] { "PaisId", "MacroindicadorId", "Anio" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MacroindicadoresSimulacion_MacroindicadorId",
                table: "MacroindicadoresSimulacion",
                column: "MacroindicadorId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfiguracionTasaRetorno");

            migrationBuilder.DropTable(
                name: "IndicadoresPorPais");

            migrationBuilder.DropTable(
                name: "MacroindicadoresSimulacion");

            migrationBuilder.DropTable(
                name: "Paises");

            migrationBuilder.DropTable(
                name: "Macroindicadores");
        }
    }
}
