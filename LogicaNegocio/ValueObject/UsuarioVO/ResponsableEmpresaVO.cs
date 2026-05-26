using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record ResponsableEmpresaVO
{
    public string Responsable { get; }

    public ResponsableEmpresaVO(string responsable)
    {
        if (string.IsNullOrWhiteSpace(responsable))
            throw new EmpresaException("El responsable de la empresa es obligatorio.");

        Responsable = responsable.Trim();
    }
}
