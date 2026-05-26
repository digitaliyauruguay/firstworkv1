using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record DescripcionOfertaLaboralVO
{
    public string Descripcion { get; }

    public DescripcionOfertaLaboralVO(string descripcion)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new OfertaLaboralException("La descripción de la oferta laboral es obligatoria.");

        Descripcion = descripcion.Trim();
    }
}
