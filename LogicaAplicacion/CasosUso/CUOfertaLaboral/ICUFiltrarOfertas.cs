using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public interface ICUFiltrarOfertas
{
    IEnumerable<DTOOfertaLaboral> Filtrar(string? texto, int? rubroId, int? puestoId, string? localidad, string? modalidad, string? jornada, string? turno, decimal? sueldoMinimo, bool? aptaPrimerEmpleo);
}
