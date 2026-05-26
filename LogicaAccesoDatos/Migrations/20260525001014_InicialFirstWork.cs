using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogicaAccesoDatos.Migrations
{
    /// <inheritdoc />
    public partial class InicialFirstWork : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rubros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreRubro = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DescripcionRubro = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rubros", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmailUsuario = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ContrasenaUsuario = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FotoPerfilUrlUsuario = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EmailVerificado = table.Column<bool>(type: "bit", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    EstadoCuenta = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TipoUsuario = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    NombreAdministrador = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ApellidoAdministrador = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PuedeAprobarEmpresas = table.Column<bool>(type: "bit", nullable: true),
                    PuedeAprobarOfertasLaborales = table.Column<bool>(type: "bit", nullable: true),
                    PuedeBloquearCuentas = table.Column<bool>(type: "bit", nullable: true),
                    PuedeModerarPublicaciones = table.Column<bool>(type: "bit", nullable: true),
                    NombreEmpresa = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ResponsableEmpresa = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    TelefonoEmpresa = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    DireccionEmpresa = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LocalidadEmpresa = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RutEmpresa = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    DescripcionEmpresa = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PublicacionLibre = table.Column<bool>(type: "bit", nullable: true),
                    OfertasAprobadasHistoricas = table.Column<int>(type: "int", nullable: true),
                    NombreTrabajador = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ApellidoTrabajador = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CedulaTrabajador = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    TelefonoTrabajador = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    DireccionTrabajador = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LocalidadTrabajador = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EdadTrabajador = table.Column<int>(type: "int", nullable: true),
                    DisponibilidadHorariaTrabajador = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ExperienciaPreviaTrabajador = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CartaPresentacionTrabajador = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Puestos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombrePuesto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DescripcionPuesto = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RubroId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Puestos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Puestos_Rubros_RubroId",
                        column: x => x.RubroId,
                        principalTable: "Rubros",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CvArchivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreArchivoCv = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RutaArchivoCv = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContentTypeCv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TamanoBytesCv = table.Column<long>(type: "bigint", nullable: false),
                    TrabajadorId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CvArchivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CvArchivos_Usuarios_TrabajadorId",
                        column: x => x.TrabajadorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OfertasLaborales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TituloOferta = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DescripcionOferta = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    RequisitosOferta = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    SueldoMinimoOferta = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SueldoMaximoOferta = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UbicacionOferta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    LocalidadOferta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModalidadTrabajo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    JornadaTrabajo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TurnoTrabajo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TipoContrato = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    RubroId = table.Column<int>(type: "int", nullable: false),
                    PuestoId = table.Column<int>(type: "int", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    EstadoOfertaLaboral = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    RequiereExperiencia = table.Column<bool>(type: "bit", nullable: false),
                    AptaPrimerEmpleo = table.Column<bool>(type: "bit", nullable: false),
                    VacantesOferta = table.Column<int>(type: "int", nullable: false),
                    FechaPublicacionOferta = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalizacionOferta = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfertasLaborales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfertasLaborales_Puestos_PuestoId",
                        column: x => x.PuestoId,
                        principalTable: "Puestos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OfertasLaborales_Rubros_RubroId",
                        column: x => x.RubroId,
                        principalTable: "Rubros",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OfertasLaborales_Usuarios_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Postulaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfertaLaboralId = table.Column<int>(type: "int", nullable: false),
                    TrabajadorId = table.Column<int>(type: "int", nullable: false),
                    MensajePresentacionPostulacion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    EstadoPostulacion = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    FueContratado = table.Column<bool>(type: "bit", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Postulaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Postulaciones_OfertasLaborales_OfertaLaboralId",
                        column: x => x.OfertaLaboralId,
                        principalTable: "OfertasLaborales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Postulaciones_Usuarios_TrabajadorId",
                        column: x => x.TrabajadorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CvArchivos_TrabajadorId",
                table: "CvArchivos",
                column: "TrabajadorId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OfertasLaborales_EmpresaId",
                table: "OfertasLaborales",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_OfertasLaborales_PuestoId",
                table: "OfertasLaborales",
                column: "PuestoId");

            migrationBuilder.CreateIndex(
                name: "IX_OfertasLaborales_RubroId",
                table: "OfertasLaborales",
                column: "RubroId");

            migrationBuilder.CreateIndex(
                name: "IX_Postulaciones_OfertaLaboralId",
                table: "Postulaciones",
                column: "OfertaLaboralId");

            migrationBuilder.CreateIndex(
                name: "IX_Postulaciones_TrabajadorId_OfertaLaboralId",
                table: "Postulaciones",
                columns: new[] { "TrabajadorId", "OfertaLaboralId" });

            migrationBuilder.CreateIndex(
                name: "IX_Puestos_RubroId",
                table: "Puestos",
                column: "RubroId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CvArchivos");

            migrationBuilder.DropTable(
                name: "Postulaciones");

            migrationBuilder.DropTable(
                name: "OfertasLaborales");

            migrationBuilder.DropTable(
                name: "Puestos");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Rubros");
        }
    }
}
