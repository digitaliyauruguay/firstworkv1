using LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;
using LogicaNegocio.Entidades.Archivos;

namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

public interface IRepositorioCvArchivo : IRepAdd<CvArchivo>, IRepUpdate<CvArchivo>, IRepDelete<CvArchivo>, IRepFindAll<CvArchivo>, IRepFindById<CvArchivo>
{
    CvArchivo? ObtenerActivoPorTrabajador(int trabajadorId);
}
