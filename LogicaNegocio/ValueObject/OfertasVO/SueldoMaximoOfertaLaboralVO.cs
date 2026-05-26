using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record SueldoMaximoOfertaLaboralVO
{
    public decimal? SueldoMaximo { get; }

    public SueldoMaximoOfertaLaboralVO(decimal? sueldoMaximo)
    {
        if (sueldoMaximo.HasValue && sueldoMaximo.Value < 0)
            throw new OfertaLaboralException("El sueldo máximo no puede ser negativo.");

        SueldoMaximo = sueldoMaximo;
    }
}
