using LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;
using LogicaNegocio.Entidades.Ofertas;
using LogicaNegocio.Enums;

namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

public interface IRepositorioOfertaLaboral : IRepAdd<OfertaLaboral>, IRepUpdate<OfertaLaboral>, IRepDelete<OfertaLaboral>, IRepFindAll<OfertaLaboral>, IRepFindById<OfertaLaboral>
{
    IEnumerable<OfertaLaboral> ObtenerActivasCatalogo();
    IEnumerable<OfertaLaboral> ObtenerPorEmpresa(int empresaId);
    IEnumerable<OfertaLaboral> ObtenerPendientesAprobacion();
    IEnumerable<OfertaLaboral> Filtrar(string? texto, int? rubroId, int? puestoId, string? localidad, ModalidadTrabajo? modalidad, JornadaTrabajo? jornada, TurnoTrabajo? turno, decimal? sueldoMinimo, bool? aptaPrimerEmpleo);
}
