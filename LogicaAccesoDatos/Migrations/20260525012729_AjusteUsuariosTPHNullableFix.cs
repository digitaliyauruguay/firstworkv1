using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogicaAccesoDatos.Migrations
{
    /// <inheritdoc />
    public partial class AjusteUsuariosTPHNullableFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_TipoUsuario",
                table: "Usuarios",
                column: "TipoUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_OfertasLaborales_Activa",
                table: "OfertasLaborales",
                column: "Activa");

            migrationBuilder.CreateIndex(
                name: "IX_OfertasLaborales_EstadoOfertaLaboral",
                table: "OfertasLaborales",
                column: "EstadoOfertaLaboral");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_TipoUsuario",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_OfertasLaborales_Activa",
                table: "OfertasLaborales");

            migrationBuilder.DropIndex(
                name: "IX_OfertasLaborales_EstadoOfertaLaboral",
                table: "OfertasLaborales");
        }
    }
}
