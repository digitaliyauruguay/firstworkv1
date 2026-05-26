using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaAplicacion.CasosUso.CUPostulacion;

public class CUCambiarEstadoPostulacion : ICUCambiarEstadoPostulacion
{
    public IRepositorioPostulacion RepoPostulaciones { get; set; }

    public CUCambiarEstadoPostulacion(IRepositorioPostulacion repoPostulaciones)
    {
        RepoPostulaciones = repoPostulaciones;
    }

    public DTOPostulacion CambiarEstado(DTOCambioEstadoPostulacion dto)
    {
        if (dto == null) throw new PostulacionException("Datos inválidos.");

        var postulacion = RepoPostulaciones.FindById(dto.PostulacionId);
        if (postulacion == null) throw new PostulacionException("No existe una postulación con ese id.");

        postulacion.EstadoPostulacion = Enum.Parse<EstadoPostulacion>(dto.EstadoPostulacion, true);
        postulacion.FueContratado = dto.FueContratado || postulacion.EstadoPostulacion == EstadoPostulacion.Contratado;
        RepoPostulaciones.Update(postulacion);

        return MapperOferta.PostulacionToDto(postulacion);
    }
}
