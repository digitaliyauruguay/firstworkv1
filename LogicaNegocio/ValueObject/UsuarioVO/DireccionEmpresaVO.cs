using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record DireccionEmpresaVO
{
    public string Direccion { get; }

    public DireccionEmpresaVO(string direccion)
    {
        if (string.IsNullOrWhiteSpace(direccion))
            throw new EmpresaException("La dirección de la empresa es obligatoria.");

        Direccion = direccion.Trim();
    }
}
