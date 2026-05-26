using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record DisponibilidadHorariaTrabajadorVO
{
    public string DisponibilidadHoraria { get; }

    public DisponibilidadHorariaTrabajadorVO(string disponibilidadHoraria)
    {
        if (string.IsNullOrWhiteSpace(disponibilidadHoraria))
            throw new TrabajadorException("La disponibilidad horaria del trabajador es obligatoria.");

        DisponibilidadHoraria = disponibilidadHoraria.Trim();
    }
}
