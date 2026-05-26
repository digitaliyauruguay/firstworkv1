using LogicaNegocio.ValueObjects.Ofertas;

namespace LogicaNegocio.Entidades.Ofertas;

public class Puesto
{
    public int Id { get; set; }

    public NombrePuestoVO Nombre { get; set; } = default!;
    public DescripcionPuestoVO? Descripcion { get; set; }

    public int RubroId { get; set; }
    public Rubro Rubro { get; set; } = default!;

    public bool Activo { get; set; }

    public List<OfertaLaboral> OfertasLaborales { get; set; } = new();

    protected Puesto() { }

    public Puesto(
        NombrePuestoVO nombre,
        DescripcionPuestoVO? descripcion,
        int rubroId,
        bool activo)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        RubroId = rubroId;
        Activo = activo;
    }
}
