namespace LogicaNegocio.Excepciones.Usuarios;

public class UsuarioException : Exception
{
    public UsuarioException(string mensaje) : base(mensaje) { }
}
