using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record TituloOfertaLaboralVO
{
    public string Titulo { get; }

    public TituloOfertaLaboralVO(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new OfertaLaboralException("El título de la oferta laboral es obligatorio.");

        Titulo = titulo.Trim();
    }
}
