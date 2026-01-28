using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiveChat.Application.Interfaces.Repositories
{
    public interface IGeneralRepository<T>
    {
        public IQueryable<T> GetAll();
        public Task<T> GetById(int id);
        public Task<T> GetByIdWithTracking(int id);
        public Task Delete(int id);
        public Task Add(T entity);
        public Task Update(T entity);
        public Task<bool> IsExist(int id);
        Task SaveChangesAsync();
    }
}
