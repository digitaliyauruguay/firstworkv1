using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaAplicacion.CasosUso.CUPostulacion;

public class CUCancelarPostulacion : ICUCancelarPostulacion
{
    public IRepositorioPostulacion RepoPostulaciones { get; set; }

    public CUCancelarPostulacion(IRepositorioPostulacion repoPostulaciones)
    {
        RepoPostulaciones = repoPostulaciones;
    }

    public DTOPostulacion Cancelar(int postulacionId)
    {
        var postulacion = RepoPostulaciones.FindById(postulacionId);
        if (postulacion == null) throw new PostulacionException("No existe una postulación con ese id.");

        postulacion.EstadoPostulacion = EstadoPostulacion.CanceladaPorTrabajador;
        postulacion.Activa = false;
        RepoPostulaciones.Update(postulacion);

        return MapperOferta.PostulacionToDto(postulacion);
    }
}
