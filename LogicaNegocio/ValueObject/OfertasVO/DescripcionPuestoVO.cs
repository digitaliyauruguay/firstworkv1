namespace LogicaNegocio.ValueObjects.Ofertas;

public record DescripcionPuestoVO
{
    public string? Descripcion { get; }

    public DescripcionPuestoVO(string? descripcion)
    {
        Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
    }
}
