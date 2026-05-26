using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUPuesto;

public class CUEliminarPuesto : ICUEliminarPuesto
{
    public IRepositorioPuesto Repositorio { get; set; }

    public CUEliminarPuesto(IRepositorioPuesto repositorio)
    {
        Repositorio = repositorio;
    }

    public void Eliminar(int id)
    {
        Repositorio.Delete(id);
    }
}
