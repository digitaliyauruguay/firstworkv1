using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Ofertas;
using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public class CUCrearOfertaLaboral : ICUCrearOfertaLaboral
{
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }
    public IRepositorioEmpresa RepoEmpresas { get; set; }

    public CUCrearOfertaLaboral(IRepositorioOfertaLaboral repoOfertas, IRepositorioEmpresa repoEmpresas)
    {
        RepoOfertas = repoOfertas;
        RepoEmpresas = repoEmpresas;
    }

    public DTOOfertaLaboral Crear(DTOAltaOfertaLaboral dto)
    {
        if (dto == null) throw new OfertaLaboralException("Datos de oferta inválidos.");

        var empresa = RepoEmpresas.FindById(dto.EmpresaId);
        if (empresa == null) throw new EmpresaException("La empresa no existe.");
        if (!empresa.Activo || empresa.EstadoCuenta != EstadoCuenta.Aprobada)
            throw new EmpresaException("La empresa debe estar aprobada para publicar ofertas.");

        var oferta = MapperOferta.AltaOfertaToEntity(dto, empresa.PublicacionLibre);
        RepoOfertas.Add(oferta);
        return MapperOferta.OfertaToDto(oferta);
    }
}
