using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record CedulaTrabajadorVO
{
    public string Cedula { get; }

    public CedulaTrabajadorVO(string cedula)
    {
        if (string.IsNullOrWhiteSpace(cedula))
            throw new TrabajadorException("La cédula del trabajador es obligatoria.");

        Cedula = cedula.Trim();
    }
}
