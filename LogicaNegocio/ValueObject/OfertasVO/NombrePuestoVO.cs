using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record NombrePuestoVO
{
    public string Nombre { get; }

    public NombrePuestoVO(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new PuestoException("El nombre del puesto es obligatorio.");

        Nombre = nombre.Trim();
    }
}
