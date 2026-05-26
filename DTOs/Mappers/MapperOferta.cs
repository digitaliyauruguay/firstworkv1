using DTOs.DTOOfertas;
using LogicaNegocio.Entidades.Ofertas;
using LogicaNegocio.Enums;
using LogicaNegocio.ValueObjects.Ofertas;
namespace DTOs.Mappers;

public static class MapperOferta
{
    public static DTOOfertaLaboral OfertaToDto(OfertaLaboral oferta)
    {
        return new DTOOfertaLaboral
        {
            Id = oferta.Id,
            Titulo = oferta.Titulo?.Titulo,
            Descripcion = oferta.Descripcion?.Descripcion,
            Requisitos = oferta.Requisitos?.Requisitos,
            SueldoMinimo = oferta.SueldoMinimo?.SueldoMinimo,
            SueldoMaximo = oferta.SueldoMaximo?.SueldoMaximo,
            Ubicacion = oferta.Ubicacion?.Ubicacion,
            Localidad = oferta.Localidad?.Localidad,
            ModalidadTrabajo = oferta.ModalidadTrabajo.ToString(),
            JornadaTrabajo = oferta.JornadaTrabajo.ToString(),
            TurnoTrabajo = oferta.TurnoTrabajo.ToString(),
            TipoContrato = oferta.TipoContrato.ToString(),
            RubroId = oferta.RubroId,
            NombreRubro = oferta.Rubro?.Nombre?.Nombre,
            PuestoId = oferta.PuestoId,
            NombrePuesto = oferta.Puesto?.Nombre?.Nombre,
            EmpresaId = oferta.EmpresaId,
            NombreEmpresa = oferta.Empresa?.NombreEmpresa?.Nombre,
            EstadoOfertaLaboral = oferta.EstadoOfertaLaboral.ToString(),
            RequiereExperiencia = oferta.RequiereExperiencia,
            AptaPrimerEmpleo = oferta.AptaPrimerEmpleo,
            Vacantes = oferta.Vacantes?.Vacantes ?? 0,
            FechaPublicacion = oferta.FechaPublicacion?.FechaPublicacion ?? default,
            FechaFinalizacion = oferta.FechaFinalizacion?.FechaFinalizacion,
            Activa = oferta.Activa
        };
    }

    public static OfertaLaboral AltaOfertaToEntity(DTOAltaOfertaLaboral dto, bool empresaTienePublicacionLibre)
    {
        var estado = empresaTienePublicacionLibre ? EstadoOfertaLaboral.Activa : EstadoOfertaLaboral.PendienteAprobacion;
        var activa = empresaTienePublicacionLibre;

        return new OfertaLaboral(
            new TituloOfertaLaboralVO(dto.Titulo),
            new DescripcionOfertaLaboralVO(dto.Descripcion),
            new RequisitosOfertaLaboralVO(dto.Requisitos),
            new SueldoMinimoOfertaLaboralVO(dto.SueldoMinimo),
            new SueldoMaximoOfertaLaboralVO(dto.SueldoMaximo),
            new UbicacionOfertaLaboralVO(dto.Ubicacion),
            new LocalidadOfertaLaboralVO(dto.Localidad),
            Enum.Parse<ModalidadTrabajo>(dto.ModalidadTrabajo, true),
            Enum.Parse<JornadaTrabajo>(dto.JornadaTrabajo, true),
            Enum.Parse<TurnoTrabajo>(dto.TurnoTrabajo, true),
            Enum.Parse<TipoContrato>(dto.TipoContrato, true),
            dto.RubroId,
            dto.PuestoId,
            dto.EmpresaId,
            estado,
            dto.RequiereExperiencia,
            dto.AptaPrimerEmpleo,
            new VacantesOfertaLaboralVO(dto.Vacantes),
            new FechaPublicacionOfertaLaboralVO(dto.FechaPublicacion == default ? DateTime.UtcNow : dto.FechaPublicacion),
            new FechaFinalizacionOfertaLaboralVO(dto.FechaFinalizacion),
            activa
        );
    }

    public static DTOPostulacion PostulacionToDto(Postulacion postulacion)
    {
        return new DTOPostulacion
        {
            Id = postulacion.Id,
            OfertaLaboralId = postulacion.OfertaLaboralId,
            TituloOferta = postulacion.OfertaLaboral?.Titulo?.Titulo,
            TrabajadorId = postulacion.TrabajadorId,
            NombreTrabajador = postulacion.Trabajador?.Nombre?.Nombre,
            ApellidoTrabajador = postulacion.Trabajador?.Apellido?.Apellido,
            MensajePresentacion = postulacion.MensajePresentacion?.MensajePresentacion,
            EstadoPostulacion = postulacion.EstadoPostulacion.ToString(),
            FueContratado = postulacion.FueContratado,
            Activa = postulacion.Activa
        };
    }

    public static Postulacion AltaPostulacionToEntity(DTOAltaPostulacion dto)
    {
        return new Postulacion(
            dto.OfertaLaboralId,
            dto.TrabajadorId,
            new MensajePresentacionPostulacionVO(dto.MensajePresentacion),
            EstadoPostulacion.Enviada,
            false,
            true
        );
    }

    public static DTORubro RubroToDto(Rubro rubro)
    {
        return new DTORubro
        {
            Id = rubro.Id,
            Nombre = rubro.Nombre?.Nombre,
            Descripcion = rubro.Descripcion?.Descripcion,
            Activo = rubro.Activo
        };
    }

    public static Rubro AltaRubroToEntity(DTOAltaRubro dto)
    {
        return new Rubro(new NombreRubroVO(dto.Nombre), new DescripcionRubroVO(dto.Descripcion), true);
    }

    public static DTOPuesto PuestoToDto(Puesto puesto)
    {
        return new DTOPuesto
        {
            Id = puesto.Id,
            Nombre = puesto.Nombre?.Nombre,
            Descripcion = puesto.Descripcion?.Descripcion,
            RubroId = puesto.RubroId,
            NombreRubro = puesto.Rubro?.Nombre?.Nombre,
            Activo = puesto.Activo
        };
    }

    public static Puesto AltaPuestoToEntity(DTOAltaPuesto dto)
    {
        return new Puesto(new NombrePuestoVO(dto.Nombre), new DescripcionPuestoVO(dto.Descripcion), dto.RubroId, true);
    }
}
