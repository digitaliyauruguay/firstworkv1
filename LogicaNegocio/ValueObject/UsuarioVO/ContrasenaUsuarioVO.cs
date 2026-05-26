using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record ContrasenaUsuarioVO
{
    public string Contrasena { get; }

    public ContrasenaUsuarioVO(string contrasena)
    {
        if (string.IsNullOrWhiteSpace(contrasena))
            throw new UsuarioException("La contraseña del usuario es obligatoria.");

        if (contrasena.Length < 8)
            throw new UsuarioException("La contraseña del usuario debe tener al menos 8 caracteres.");

        Contrasena = contrasena;
    }
}
