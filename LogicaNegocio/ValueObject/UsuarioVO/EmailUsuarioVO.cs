using LogicaNegocio.Excepciones.Usuarios;
using LogicaNegocio.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace LogicaNegocio.ValueObjects.Usuarios;

[Owned]
public class EmailUsuarioVO : IValidable
{
    public string Email { get; private set; }

    public EmailUsuarioVO(string email)
    {
        Email = email?.Trim().ToLower();
        Validar();
    }

    public EmailUsuarioVO() { }

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Email))
            throw new UsuarioException("El email del usuario es obligatorio.");

        string pattern = @"^[a-zA-Z0-9._%+-]+@(gmail\.com)$";

        if (!Regex.IsMatch(Email, pattern))
            throw new UsuarioException("El email debe ser @gmail.com");
    }
}