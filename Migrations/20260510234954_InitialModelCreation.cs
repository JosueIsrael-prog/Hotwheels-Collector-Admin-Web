using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace HotwheelsCollector.Admin.Migrations
{
    /// <inheritdoc />
    public partial class InitialModelCreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hotwheels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdTecnico = table.Column<string>(type: "text", nullable: false),
                    NombreModelo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Serie = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AnioLanzamiento = table.Column<int>(type: "integer", nullable: false),
                    EsLimitado = table.Column<bool>(type: "boolean", nullable: false),
                    CategoriaId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotwheels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hotwheels_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hotwheels_CategoriaId",
                table: "Hotwheels",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Hotwheels_IdTecnico",
                table: "Hotwheels",
                column: "IdTecnico",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hotwheels");

            migrationBuilder.DropTable(
                name: "Categorias");
        }
    }
}
