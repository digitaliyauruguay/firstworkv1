namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;

public interface IRepFindAll<T>
{
    IEnumerable<T> FindAll();
}
