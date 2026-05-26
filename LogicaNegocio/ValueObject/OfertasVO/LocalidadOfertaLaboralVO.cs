using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record LocalidadOfertaLaboralVO
{
    public string Localidad { get; }

    public LocalidadOfertaLaboralVO(string localidad)
    {
        if (string.IsNullOrWhiteSpace(localidad))
            throw new OfertaLaboralException("La localidad de la oferta laboral es obligatoria.");

        Localidad = localidad.Trim();
    }
}
