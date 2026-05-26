using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaAplicacion.CasosUso.CUPostulacion;

public class CUPostularTrabajador : ICUPostularTrabajador
{
    public IRepositorioPostulacion RepoPostulaciones { get; set; }
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }

    public CUPostularTrabajador(IRepositorioPostulacion repoPostulaciones, IRepositorioOfertaLaboral repoOfertas)
    {
        RepoPostulaciones = repoPostulaciones;
        RepoOfertas = repoOfertas;
    }

    public DTOPostulacion Postular(DTOAltaPostulacion dto)
    {
        if (dto == null) throw new PostulacionException("Datos de postulación inválidos.");

        var oferta = RepoOfertas.FindById(dto.OfertaLaboralId);
        if (oferta == null || !oferta.Activa || oferta.EstadoOfertaLaboral != EstadoOfertaLaboral.Activa)
            throw new OfertaLaboralException("La oferta laboral no está disponible para postularse.");

        if (RepoPostulaciones.ExistePostulacionActiva(dto.TrabajadorId, dto.OfertaLaboralId))
            throw new PostulacionException("El trabajador ya tiene una postulación activa para esta oferta.");

        var postulacion = MapperOferta.AltaPostulacionToEntity(dto);
        RepoPostulaciones.Add(postulacion);
        return MapperOferta.PostulacionToDto(postulacion);
    }
}
