using LogicaNegocio.Enums;
using LogicaNegocio.ValueObjects.Usuarios;

namespace LogicaNegocio.Entidades.Usuarios;

public abstract class Usuario
{
    public int Id { get; set; }

    public EmailUsuarioVO Email { get; set; } = default!;
    public ContrasenaUsuarioVO Contrasena { get; set; } = default!;
    public FotoPerfilUrlUsuarioVO? FotoPerfilUrl { get; set; }

    public bool EmailVerificado { get; set; }
    public bool Activo { get; set; }
    public EstadoCuenta EstadoCuenta { get; set; }

    protected Usuario() { }

    protected Usuario(
        EmailUsuarioVO email,
        ContrasenaUsuarioVO contrasena,
        FotoPerfilUrlUsuarioVO? fotoPerfilUrl,
        bool emailVerificado,
        bool activo,
        EstadoCuenta estadoCuenta)
    {
        Email = email;
        Contrasena = contrasena;
        FotoPerfilUrl = fotoPerfilUrl;
        EmailVerificado = emailVerificado;
        Activo = activo;
        EstadoCuenta = estadoCuenta;
    }
}
