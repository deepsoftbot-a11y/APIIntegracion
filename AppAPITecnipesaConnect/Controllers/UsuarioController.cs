using AppAPITecnipesaConnect.Applicacion.Usuarios;
using AppAPITecnipesaConnect.Infrastructure.Auth;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace AppAPITecnipesaConnect.Controllers
{
    [RoutePrefix("api/usuario")]
    public class UsuarioController : ApiController
    {
        private readonly IAuthService _authService;
        private readonly GetUsuarios _getUsuarios;
        private readonly ILogger _logger;

        public class LoginModel
        {
            public string Usuario { get; set; }
            public string Contraseña { get; set; }
        }

        public UsuarioController(IAuthService authService, GetUsuarios getUsuarios)
        {
            _authService = authService;
            _logger = Log.ForContext<UsuarioController>();
            _getUsuarios = getUsuarios;
        }

        /// <summary>
        /// Autentica un usuario y genera un token JWT
        /// </summary>
        /// <param name="model">Credenciales del usuario</param>
        /// <returns>Token JWT si la autenticación es exitosa</returns>
        /// <response code="200">Inicio de sesión exitoso</response>
        /// <response code="401">Credenciales inválidas</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("Autentificacion")]
        public async Task<IHttpActionResult> Login([FromBody] LoginModel model)
        {
            try
            {
                _logger.Information("Intento de inicio de sesión para el usuario: {Username}", model?.Usuario);

                if (model == null || string.IsNullOrEmpty(model.Usuario) || string.IsNullOrEmpty(model.Contraseña))
                {
                    _logger.Warning("Intento de inicio de sesión con credenciales incompletas");
                    return BadRequest("Usuario y contraseña son requeridos");
                }

                var (success, usuario, token) = _authService.Authenticate(model.Usuario, model.Contraseña);
                if (!success)
                {
                    _logger.Warning("Intento de inicio de sesión fallido para el usuario: {Usuario}", model.Usuario);
                    return Unauthorized();
                }

                _logger.Information("Inicio de sesión exitoso para el usuario: {Usuario}", model.Usuario);

                return Ok(new
                {
                    token,
                    usuario = new
                    {
                        username = usuario.USU_UsuarioID,
                        tipo = usuario.SEG_ROLES.First().ROL_NombreRol,
                        nombre = usuario.USU_NombreUsuario
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error durante el proceso de inicio de sesión");
                return InternalServerError(ex);
            }
        }
        /// <summary>
        /// Obtiene todos los usuarios registrados
        /// </summary>
        /// <returns>Lista de usuarios</returns>
        /// <response code="200">Usuarios obtenidos exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpGet]
        [Route("Listar")]
        [JwtAuthorizationFilter]
        public IHttpActionResult Get()
        {
            try
            {
                _logger.Information("Iniciando obtención de todos los usuarios");

                var usuarios = _getUsuarios.AllUsuarios();

                _logger.Information("Se encontraron {Cantidad} usuarios", usuarios?.Count ?? 0);
                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener usuarios");
                return BadRequest(ex.Message);
            }
        }
    }
}
