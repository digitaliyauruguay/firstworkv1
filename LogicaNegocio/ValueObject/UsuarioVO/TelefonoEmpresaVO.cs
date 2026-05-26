using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record TelefonoEmpresaVO
{
    public string Telefono { get; }

    public TelefonoEmpresaVO(string telefono)
    {
        if (string.IsNullOrWhiteSpace(telefono))
            throw new EmpresaException("El teléfono de la empresa es obligatorio.");

        Telefono = telefono.Trim();
    }
}
