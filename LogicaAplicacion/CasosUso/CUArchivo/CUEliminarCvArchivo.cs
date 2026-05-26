using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUArchivo;

public class CUEliminarCvArchivo : ICUEliminarCvArchivo
{
    public IRepositorioCvArchivo RepoCv { get; set; }

    public CUEliminarCvArchivo(IRepositorioCvArchivo repoCv)
    {
        RepoCv = repoCv;
    }

    public void Eliminar(int id)
    {
        RepoCv.Delete(id);
    }
}
