namespace LogicaNegocio.ValueObjects.Usuarios;

public record CartaPresentacionTrabajadorVO
{
    public string? CartaPresentacion { get; }

    public CartaPresentacionTrabajadorVO(string? cartaPresentacion)
    {
        CartaPresentacion = string.IsNullOrWhiteSpace(cartaPresentacion) ? null : cartaPresentacion.Trim();
    }
}
