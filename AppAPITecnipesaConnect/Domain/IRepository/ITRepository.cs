using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Domain.IRepository
{
    public interface ITRepository<T>
    {
        List<T> GetAll();
        T GetById(string id);
        bool Create(T entity);
        bool CreateList(List<T> entity);
        void Update(T entity);
        void Delete(string id);
    }
}
