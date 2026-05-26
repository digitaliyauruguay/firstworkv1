using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record NombreAdministradorVO
{
    public string Nombre { get; }

    public NombreAdministradorVO(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new AdministradorException("El nombre del administrador es obligatorio.");

        Nombre = nombre.Trim();
    }
}
