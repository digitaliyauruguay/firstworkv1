using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record ApellidoAdministradorVO
{
    public string Apellido { get; }

    public ApellidoAdministradorVO(string apellido)
    {
        if (string.IsNullOrWhiteSpace(apellido))
            throw new AdministradorException("El apellido del administrador es obligatorio.");

        Apellido = apellido.Trim();
    }
}
