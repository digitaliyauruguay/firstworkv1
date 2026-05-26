namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;

public interface IRepFindById<T>
{
    T? FindById(int? id);
}
