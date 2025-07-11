using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class AgregarOrdenamientoCommand : IRequest<bool>
    {
        public AgregarOrdenamientoDto Ordenamiento { get; set; }
        public string UsuClave { get; set; }
        
        public AgregarOrdenamientoCommand(AgregarOrdenamientoDto ordenamiento, string usuClave)
        {
            Ordenamiento = ordenamiento;
            UsuClave = usuClave;
        }
    }
}