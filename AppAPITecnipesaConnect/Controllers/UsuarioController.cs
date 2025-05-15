using AppAPITecnipesaConnect.Applicacion.Usuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Serilog;

namespace AppAPITecnipesaConnect.Controllers
{
    public class UsuarioController : ApiController
    {
        private readonly GetUsuarios _getUsuarios;
        private readonly ILogger _logger = Log.ForContext<UsuarioController>();
        
        public UsuarioController(GetUsuarios getUsuarios)
        {
            _getUsuarios = getUsuarios;
        }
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
