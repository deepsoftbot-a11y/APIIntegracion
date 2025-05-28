using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Linq;

namespace AppAPITecnipesaConnect.Infrastructure.Auth
{
    public interface IAuthService
    {
        (bool Success, SEG_USUARIOS Usuario, string Token) Authenticate(string username, string password);
    }

    public class AuthService : IAuthService
    {
        private readonly ITRepository<SEG_USUARIOS> _usuarioRepository;
        private readonly IJwtService _jwtService;

        public AuthService(ITRepository<SEG_USUARIOS> usuarioRepository, IJwtService jwtService)
        {
            _usuarioRepository = usuarioRepository;
            _jwtService = jwtService;
        }

        public (bool Success, SEG_USUARIOS Usuario, string Token) Authenticate(string username, string password)
        {
            var usuario = _usuarioRepository.GetAll().FirstOrDefault(u => u.USU_UsuarioID == username);
            if (usuario == null)
                return (false, null, null);

            var inputPasswordHash = PasswordHasher.ComputeSha256Hash(password);
            if (!string.Equals(usuario.USU_ContraseñaHash, inputPasswordHash, System.StringComparison.OrdinalIgnoreCase))
                return (false, null, null);

            var token = _jwtService.GenerateToken(
                usuario.USU_UsuarioID,
                usuario.USU_NombreUsuario,
                new[] { usuario.SEG_ROLES.First().ROL_NombreRol ?? "NA" }
            );
            return (true, usuario, token);
        }
    }
}