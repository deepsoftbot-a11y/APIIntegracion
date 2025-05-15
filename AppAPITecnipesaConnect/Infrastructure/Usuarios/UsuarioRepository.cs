using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Infrastructure.Usuarios
{
    public class UsuarioRepository : ITRepository<SEG_USUARIOS>
    {
        private readonly BD_TCEntities _context;
        public UsuarioRepository(BD_TCEntities context)
        {
            _context = context;
        }

        public bool Create(SEG_USUARIOS entity)
        {
            throw new NotImplementedException();
        }

        public bool CreateList(List<SEG_USUARIOS> entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(string id)
        {
            throw new NotImplementedException();
        }

        public List<SEG_USUARIOS> GetAll()
        {
            try
            {
                return _context.SEG_USUARIOS.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los usuarios", ex);
            }
        }

        public SEG_USUARIOS GetById(string id)
        {
            throw new NotImplementedException();
        }

        public void Update(SEG_USUARIOS entity)
        {
            throw new NotImplementedException();
        }
    }
}