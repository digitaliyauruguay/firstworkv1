using DTOs.DTOUsuarios;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WebApiFirstWrok.Token
{
    public class ManejadorToken
    {
        public static string CrearToken(DTOUsuarioLoginResponse dtoUsuario)
        {
            byte[] clave = Encoding.ASCII.GetBytes("ZWRpw6fDo28gZW0gY29tcHV0YWRvcmE=");

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();

            SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, dtoUsuario.Id.ToString()),
                    new Claim(ClaimTypes.Email, dtoUsuario.Email ?? string.Empty),
                    new Claim(ClaimTypes.Role, dtoUsuario.TipoUsuario ?? string.Empty),
                    new Claim("tipoUsuario", dtoUsuario.TipoUsuario ?? string.Empty),
                    new Claim("estadoCuenta", dtoUsuario.EstadoCuenta ?? string.Empty)
                }),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(clave),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}