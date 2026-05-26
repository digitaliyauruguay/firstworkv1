using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record ApellidoTrabajadorVO
{
    public string Apellido { get; }

    public ApellidoTrabajadorVO(string apellido)
    {
        if (string.IsNullOrWhiteSpace(apellido))
            throw new TrabajadorException("El apellido del trabajador es obligatorio.");

        Apellido = apellido.Trim();
    }
}
