namespace LogicaNegocio.ValueObjects.Usuarios;

public record FotoPerfilUrlUsuarioVO
{
    public string? FotoPerfilUrl { get; }

    public FotoPerfilUrlUsuarioVO(string? fotoPerfilUrl)
    {
        FotoPerfilUrl = string.IsNullOrWhiteSpace(fotoPerfilUrl) ? null : fotoPerfilUrl.Trim();
    }
}
