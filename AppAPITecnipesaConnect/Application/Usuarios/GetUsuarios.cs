using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Domain.Usuarios.Mapper;
using AppAPITecnipesaConnect.Domain.Usuarios.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Serilog;

namespace AppAPITecnipesaConnect.Applicacion.Usuarios
{
    public class GetUsuarios
    {
        private readonly ITRepository<SEG_USUARIOS> _usuarioRepository;
        private readonly MapUsuarios _mapUsuarios;
        private readonly ILogger _logger = Log.ForContext<GetUsuarios>();
        
        public GetUsuarios(ITRepository<SEG_USUARIOS> usuarioRepository, MapUsuarios mapUsuarios)
        {
            _usuarioRepository = usuarioRepository;
            _mapUsuarios = mapUsuarios;
        }

        public List<Usuarios_mdl> AllUsuarios()
        {
            try
            {
                _logger.Information("Iniciando obtención de todos los usuarios desde la base de datos");
                
                var usuarios = _usuarioRepository.GetAll();

                if (usuarios == null)
                {
                    _logger.Warning("No se encontraron usuarios en la base de datos");
                    throw new Exception("No se encontraron usuarios.");
                }

                _logger.Debug("Obtenidos {Cantidad} usuarios de la base de datos", usuarios?.Count ?? 0);
                
                // Se mapean los usuarios
                var allUsuarios = _mapUsuarios.CombinarLista(usuarios);
                
                _logger.Information("Mapeo completado. Total usuarios mapeados: {Cantidad}", allUsuarios?.Count ?? 0);
                return allUsuarios;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener y mapear usuarios");
                throw;
            }
        }
    }
}