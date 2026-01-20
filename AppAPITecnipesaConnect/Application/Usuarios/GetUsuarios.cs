using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Domain.Usuarios.Mapper;
using AppAPITecnipesaConnect.Domain.Usuarios.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using Serilog;
using System;
using System.Collections.Generic;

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
                var usuarios = _usuarioRepository.GetAll();

                if (usuarios == null)
                {
                    _logger.Warning("No se encontraron usuarios en la base de datos");
                    throw new Exception("No se encontraron usuarios.");
                }

                // Se mapean los usuarios
                var allUsuarios = _mapUsuarios.CombinarLista(usuarios);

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