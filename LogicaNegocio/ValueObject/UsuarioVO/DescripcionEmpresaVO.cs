using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record DescripcionEmpresaVO
{
    public string Descripcion { get; }

    public DescripcionEmpresaVO(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new EmpresaException("La descripción de la empresa es obligatoria.");

        Descripcion = descripcion.Trim();
    }
}
