using LogicaNegocio.Entidades.Usuarios;
using LogicaNegocio.Enums;
using LogicaNegocio.ValueObjects.Ofertas;

namespace LogicaNegocio.Entidades.Ofertas;

public class Postulacion
{
    public int Id { get; set; }

    public int OfertaLaboralId { get; set; }
    public OfertaLaboral OfertaLaboral { get; set; } = default!;

    public int TrabajadorId { get; set; }
    public Trabajador Trabajador { get; set; } = default!;

    public MensajePresentacionPostulacionVO? MensajePresentacion { get; set; }
    public EstadoPostulacion EstadoPostulacion { get; set; }

    public bool FueContratado { get; set; }
    public bool Activa { get; set; }

    protected Postulacion() { }

    public Postulacion(
        int ofertaLaboralId,
        int trabajadorId,
        MensajePresentacionPostulacionVO? mensajePresentacion,
        EstadoPostulacion estadoPostulacion,
        bool fueContratado,
        bool activa)
    {
        OfertaLaboralId = ofertaLaboralId;
        TrabajadorId = trabajadorId;
        MensajePresentacion = mensajePresentacion;
        EstadoPostulacion = estadoPostulacion;
        FueContratado = fueContratado;
        Activa = activa;
    }
}
