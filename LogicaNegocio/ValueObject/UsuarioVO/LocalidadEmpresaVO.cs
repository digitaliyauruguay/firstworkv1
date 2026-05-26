using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record LocalidadEmpresaVO
{
    public string Localidad { get; }

    public LocalidadEmpresaVO(string localidad)
    {
        if (string.IsNullOrWhiteSpace(localidad))
            throw new EmpresaException("La localidad de la empresa es obligatoria.");

        Localidad = localidad.Trim();
    }
}
