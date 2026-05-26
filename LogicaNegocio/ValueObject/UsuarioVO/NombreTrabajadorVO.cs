using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record NombreTrabajadorVO
{
    public string Nombre { get; }

    public NombreTrabajadorVO(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new TrabajadorException("El nombre del trabajador es obligatorio.");

        Nombre = nombre.Trim();
    }
}
