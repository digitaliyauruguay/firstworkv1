namespace LogicaNegocio.ValueObjects.Ofertas;

public record FechaFinalizacionOfertaLaboralVO
{
    public DateTime? FechaFinalizacion { get; }

    public FechaFinalizacionOfertaLaboralVO(DateTime? fechaFinalizacion)
    {
        FechaFinalizacion = fechaFinalizacion;
    }
}
