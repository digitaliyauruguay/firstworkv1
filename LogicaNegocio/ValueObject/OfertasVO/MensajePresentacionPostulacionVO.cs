namespace LogicaNegocio.ValueObjects.Ofertas;

public record MensajePresentacionPostulacionVO
{
    public string? MensajePresentacion { get; }

    public MensajePresentacionPostulacionVO(string? mensajePresentacion)
    {
        MensajePresentacion = string.IsNullOrWhiteSpace(mensajePresentacion) ? null : mensajePresentacion.Trim();
    }
}
