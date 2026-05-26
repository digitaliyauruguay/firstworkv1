using LogicaNegocio.Entidades.Usuarios;
using LogicaNegocio.Enums;
using LogicaNegocio.ValueObjects.Ofertas;

namespace LogicaNegocio.Entidades.Ofertas;

public class OfertaLaboral
{
    public int Id { get; set; }

    public TituloOfertaLaboralVO Titulo { get; set; } = default!;
    public DescripcionOfertaLaboralVO Descripcion { get; set; } = default!;
    public RequisitosOfertaLaboralVO Requisitos { get; set; } = default!;

    public SueldoMinimoOfertaLaboralVO? SueldoMinimo { get; set; }
    public SueldoMaximoOfertaLaboralVO? SueldoMaximo { get; set; }

    public UbicacionOfertaLaboralVO Ubicacion { get; set; } = default!;
    public LocalidadOfertaLaboralVO Localidad { get; set; } = default!;

    public ModalidadTrabajo ModalidadTrabajo { get; set; }
    public JornadaTrabajo JornadaTrabajo { get; set; }
    public TurnoTrabajo TurnoTrabajo { get; set; }
    public TipoContrato TipoContrato { get; set; }

    public int RubroId { get; set; }
    public Rubro Rubro { get; set; } = default!;

    public int PuestoId { get; set; }
    public Puesto Puesto { get; set; } = default!;

    public int EmpresaId { get; set; }
    public Empresa Empresa { get; set; } = default!;

    public EstadoOfertaLaboral EstadoOfertaLaboral { get; set; }

    public bool RequiereExperiencia { get; set; }
    public bool AptaPrimerEmpleo { get; set; }

    public VacantesOfertaLaboralVO Vacantes { get; set; } = default!;
    public FechaPublicacionOfertaLaboralVO FechaPublicacion { get; set; } = default!;
    public FechaFinalizacionOfertaLaboralVO? FechaFinalizacion { get; set; }

    public bool Activa { get; set; }

    public List<Postulacion> Postulaciones { get; set; } = new();

    protected OfertaLaboral() { }

    public OfertaLaboral(
        TituloOfertaLaboralVO titulo,
        DescripcionOfertaLaboralVO descripcion,
        RequisitosOfertaLaboralVO requisitos,
        SueldoMinimoOfertaLaboralVO? sueldoMinimo,
        SueldoMaximoOfertaLaboralVO? sueldoMaximo,
        UbicacionOfertaLaboralVO ubicacion,
        LocalidadOfertaLaboralVO localidad,
        ModalidadTrabajo modalidadTrabajo,
        JornadaTrabajo jornadaTrabajo,
        TurnoTrabajo turnoTrabajo,
        TipoContrato tipoContrato,
        int rubroId,
        int puestoId,
        int empresaId,
        EstadoOfertaLaboral estadoOfertaLaboral,
        bool requiereExperiencia,
        bool aptaPrimerEmpleo,
        VacantesOfertaLaboralVO vacantes,
        FechaPublicacionOfertaLaboralVO fechaPublicacion,
        FechaFinalizacionOfertaLaboralVO? fechaFinalizacion,
        bool activa)
    {
        Titulo = titulo;
        Descripcion = descripcion;
        Requisitos = requisitos;
        SueldoMinimo = sueldoMinimo;
        SueldoMaximo = sueldoMaximo;
        Ubicacion = ubicacion;
        Localidad = localidad;
        ModalidadTrabajo = modalidadTrabajo;
        JornadaTrabajo = jornadaTrabajo;
        TurnoTrabajo = turnoTrabajo;
        TipoContrato = tipoContrato;
        RubroId = rubroId;
        PuestoId = puestoId;
        EmpresaId = empresaId;
        EstadoOfertaLaboral = estadoOfertaLaboral;
        RequiereExperiencia = requiereExperiencia;
        AptaPrimerEmpleo = aptaPrimerEmpleo;
        Vacantes = vacantes;
        FechaPublicacion = fechaPublicacion;
        FechaFinalizacion = fechaFinalizacion;
        Activa = activa;
    }
}
