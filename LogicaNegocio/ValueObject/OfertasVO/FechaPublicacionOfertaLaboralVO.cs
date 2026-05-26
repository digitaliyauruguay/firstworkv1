using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record FechaPublicacionOfertaLaboralVO
{
    public DateTime FechaPublicacion { get; }

    public FechaPublicacionOfertaLaboralVO(DateTime fechaPublicacion)
    {
        if (fechaPublicacion == default)
            throw new OfertaLaboralException("La fecha de publicación de la oferta laboral es obligatoria.");

        FechaPublicacion = fechaPublicacion;
    }
}
