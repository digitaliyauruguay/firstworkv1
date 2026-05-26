using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record LocalidadTrabajadorVO
{
    public string Localidad { get; }

    public LocalidadTrabajadorVO(string localidad)
    {
        if (string.IsNullOrWhiteSpace(localidad))
            throw new TrabajadorException("La localidad del trabajador es obligatoria.");

        Localidad = localidad.Trim();
    }
}
