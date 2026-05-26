namespace LogicaNegocio.ValueObjects.Ofertas;

public record DescripcionRubroVO
{
    public string? Descripcion { get; }

    public DescripcionRubroVO(string? descripcion)
    {
        Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
    }
}
