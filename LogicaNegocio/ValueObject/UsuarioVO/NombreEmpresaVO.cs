using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record NombreEmpresaVO
{
    public string Nombre { get; }

    public NombreEmpresaVO(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new EmpresaException("El nombre de la empresa es obligatorio.");

        Nombre = nombre.Trim();
    }
}
