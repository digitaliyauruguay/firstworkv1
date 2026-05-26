using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaNegocio.ValueObjects.Usuarios;

public record EdadTrabajadorVO
{
    public int Edad { get; }

    public EdadTrabajadorVO(int edad)
    {
        if (edad < 14)
            throw new TrabajadorException("La edad del trabajador no puede ser menor a 14.");

        if (edad > 100)
            throw new TrabajadorException("La edad del trabajador no puede ser mayor a 100.");

        Edad = edad;
    }
}
