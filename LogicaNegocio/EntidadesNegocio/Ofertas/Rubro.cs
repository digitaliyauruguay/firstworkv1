using LogicaNegocio.ValueObjects.Ofertas;

namespace LogicaNegocio.Entidades.Ofertas;

public class Rubro
{
    public int Id { get; set; }

    public NombreRubroVO Nombre { get; set; } = default!;
    public DescripcionRubroVO? Descripcion { get; set; }

    public bool Activo { get; set; }

    public List<Puesto> Puestos { get; set; } = new();
    public List<OfertaLaboral> OfertasLaborales { get; set; } = new();

    protected Rubro() { }

    public Rubro(
        NombreRubroVO nombre,
        DescripcionRubroVO? descripcion,
        bool activo)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        Activo = activo;
    }
}
