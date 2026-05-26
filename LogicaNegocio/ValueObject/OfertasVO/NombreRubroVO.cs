using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record NombreRubroVO
{
    public string Nombre { get; }

    public NombreRubroVO(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new RubroException("El nombre del rubro es obligatorio.");

        Nombre = nombre.Trim();
    }
}
