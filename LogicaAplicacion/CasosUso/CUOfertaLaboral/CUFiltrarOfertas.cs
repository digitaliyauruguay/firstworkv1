using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Enums;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public class CUFiltrarOfertas : ICUFiltrarOfertas
{
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }

    public CUFiltrarOfertas(IRepositorioOfertaLaboral repoOfertas)
    {
        RepoOfertas = repoOfertas;
    }

    public IEnumerable<DTOOfertaLaboral> Filtrar(string? texto, int? rubroId, int? puestoId, string? localidad, string? modalidad, string? jornada, string? turno, decimal? sueldoMinimo, bool? aptaPrimerEmpleo)
    {
        ModalidadTrabajo? modalidadEnum = Enum.TryParse<ModalidadTrabajo>(modalidad, true, out var m) ? m : null;
        JornadaTrabajo? jornadaEnum = Enum.TryParse<JornadaTrabajo>(jornada, true, out var j) ? j : null;
        TurnoTrabajo? turnoEnum = Enum.TryParse<TurnoTrabajo>(turno, true, out var t) ? t : null;

        return RepoOfertas.Filtrar(texto, rubroId, puestoId, localidad, modalidadEnum, jornadaEnum, turnoEnum, sueldoMinimo, aptaPrimerEmpleo)
            .Select(MapperOferta.OfertaToDto)
            .ToList();
    }
}
