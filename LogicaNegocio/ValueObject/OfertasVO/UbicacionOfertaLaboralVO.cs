using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record UbicacionOfertaLaboralVO
{
    public string Ubicacion { get; }

    public UbicacionOfertaLaboralVO(string ubicacion)
    {
        if (string.IsNullOrWhiteSpace(ubicacion))
            throw new OfertaLaboralException("La ubicación de la oferta laboral es obligatoria.");

        Ubicacion = ubicacion.Trim();
    }
}
