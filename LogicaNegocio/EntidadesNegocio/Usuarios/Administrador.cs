using LogicaNegocio.Enums;
using LogicaNegocio.ValueObjects.Usuarios;

namespace LogicaNegocio.Entidades.Usuarios;

public class Administrador : Usuario
{
    public NombreAdministradorVO Nombre { get; set; } = default!;
    public ApellidoAdministradorVO Apellido { get; set; } = default!;

    public bool PuedeAprobarEmpresas { get; set; }
    public bool PuedeAprobarOfertasLaborales { get; set; }
    public bool PuedeBloquearCuentas { get; set; }
    public bool PuedeModerarPublicaciones { get; set; }

    protected Administrador() { }

    public Administrador(
        EmailUsuarioVO email,
        ContrasenaUsuarioVO contrasena,
        FotoPerfilUrlUsuarioVO? fotoPerfilUrl,
        bool emailVerificado,
        bool activo,
        EstadoCuenta estadoCuenta,
        NombreAdministradorVO nombre,
        ApellidoAdministradorVO apellido,
        bool puedeAprobarEmpresas,
        bool puedeAprobarOfertasLaborales,
        bool puedeBloquearCuentas,
        bool puedeModerarPublicaciones)
        : base(email, contrasena, fotoPerfilUrl, emailVerificado, activo, estadoCuenta)
    {
        Nombre = nombre;
        Apellido = apellido;
        PuedeAprobarEmpresas = puedeAprobarEmpresas;
        PuedeAprobarOfertasLaborales = puedeAprobarOfertasLaborales;
        PuedeBloquearCuentas = puedeBloquearCuentas;
        PuedeModerarPublicaciones = puedeModerarPublicaciones;
    }
}
