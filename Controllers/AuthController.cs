using Grupo12.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Grupo12.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        //Llave secreta en un proyecto real se debe guardar en appsettings.json
        private readonly string secretKey = "EstaEClavedeEquiposDemodulo8ultimaclase!";

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            //Validar usuario con un usuario, ejemplo con usuario fijo
            if (model.Username != "admin" || model.Password != "1234")
                return Unauthorized(new { mensaje = "Usuario o contraseña incorrecta" });

            // Crear llave de firma
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //información que llevará el token
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, model.Username),
                new Claim("Grupo", "12")
            };

            // Crear el token
            var token = new JwtSecurityToken(
                issuer: "Grupo12",
                audience: "Grupo12",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            //  Convertir el token a string
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            // Respuesta con el token
            return Ok(new { token = jwt });
        }
    }
}

