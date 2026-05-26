using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record DireccionTrabajadorVO
{
    public string Direccion { get; }

    public DireccionTrabajadorVO(string direccion)
    {
        if (string.IsNullOrWhiteSpace(direccion))
            throw new TrabajadorException("La dirección del trabajador es obligatoria.");

        Direccion = direccion.Trim();
    }
}
