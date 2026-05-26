namespace LogicaNegocio.ValueObjects.Usuarios;

public record ExperienciaPreviaTrabajadorVO
{
    public string? ExperienciaPrevia { get; }

    public ExperienciaPreviaTrabajadorVO(string? experienciaPrevia)
    {
        ExperienciaPrevia = string.IsNullOrWhiteSpace(experienciaPrevia) ? null : experienciaPrevia.Trim();
    }
}
