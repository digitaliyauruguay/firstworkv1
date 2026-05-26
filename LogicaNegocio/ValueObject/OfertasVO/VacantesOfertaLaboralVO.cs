using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record VacantesOfertaLaboralVO
{
    public int Vacantes { get; }

    public VacantesOfertaLaboralVO(int vacantes)
    {
        if (vacantes <= 0)
            throw new OfertaLaboralException("La cantidad de vacantes debe ser mayor a cero.");

        Vacantes = vacantes;
    }
}
