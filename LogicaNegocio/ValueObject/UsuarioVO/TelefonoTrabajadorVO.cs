using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record TelefonoTrabajadorVO
{
    public string Telefono { get; }

    public TelefonoTrabajadorVO(string telefono)
    {
        if (string.IsNullOrWhiteSpace(telefono))
            throw new TrabajadorException("El teléfono del trabajador es obligatorio.");

        Telefono = telefono.Trim();
    }
}
