using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record SueldoMinimoOfertaLaboralVO
{
    public decimal? SueldoMinimo { get; }

    public SueldoMinimoOfertaLaboralVO(decimal? sueldoMinimo)
    {
        if (sueldoMinimo.HasValue && sueldoMinimo.Value < 0)
            throw new OfertaLaboralException("El sueldo mínimo no puede ser negativo.");

        SueldoMinimo = sueldoMinimo;
    }
}
