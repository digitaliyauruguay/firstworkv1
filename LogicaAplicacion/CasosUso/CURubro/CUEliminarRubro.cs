using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CURubro;

public class CUEliminarRubro : ICUEliminarRubro
{
    public IRepositorioRubro Repositorio { get; set; }

    public CUEliminarRubro(IRepositorioRubro repositorio)
    {
        Repositorio = repositorio;
    }

    public void Eliminar(int id)
    {
        Repositorio.Delete(id);
    }
}
