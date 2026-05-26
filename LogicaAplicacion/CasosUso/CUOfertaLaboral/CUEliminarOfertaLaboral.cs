using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public class CUEliminarOfertaLaboral : ICUEliminarOfertaLaboral
{
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }

    public CUEliminarOfertaLaboral(IRepositorioOfertaLaboral repoOfertas)
    {
        RepoOfertas = repoOfertas;
    }

    public void Eliminar(int id)
    {
        RepoOfertas.Delete(id);
    }
}
