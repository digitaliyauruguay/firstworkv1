namespace LogicaNegocio.ValueObjects.Usuarios;

public record RutEmpresaVO
{
    public string? Rut { get; }

    public RutEmpresaVO(string? rut)
    {
        Rut = string.IsNullOrWhiteSpace(rut) ? null : rut.Trim();
    }
}
