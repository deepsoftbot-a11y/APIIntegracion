using MediatR;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class DeleteProductoCommand : IRequest<bool>
    {
        public string Id { get; }

        public DeleteProductoCommand(string id)
        {
            Id = id;
        }
    }
} 