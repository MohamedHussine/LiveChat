using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Application.Interfaces.Repositories;
using LiveChat.Domain.Entities;
using LiveChat.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace LiveChat.Infrastructure.Repositories
{
    public class GeneralRepository<T> : IGeneralRepository<T> where T: BaseEntity
    {
        Context _context;
        DbSet<T> _dbset;
        public GeneralRepository(Context context)
        {
            _context = context;
            _dbset = _context.Set<T>();
        }

        public async Task Add(T entity)
        {
            _dbset.Add(entity);
            await SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var entity = await GetByIdWithTracking(id);
            if (entity != null)
            {
                entity.IsDeleted = true;
            }

        }

        public IQueryable<T> GetAll()
        {
            var res = _dbset.Where(x => !x.IsDeleted);
            return res;
        }

        public async Task<T> GetById(int id)
        {
            var res = await _dbset.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            return res;
        }

        public async Task<T> GetByIdWithTracking(int id)
        {
            var res = await _dbset.AsTracking().FirstOrDefaultAsync(x => x.Id.Equals(id) && !x.IsDeleted);
            return res;
        }

        public async Task Update(T entity)
        {
            _dbset.Update(entity);
            await SaveChangesAsync();
        }
        public async Task<bool> IsExist(int id)
        {
            var res = await _dbset.AnyAsync(x => x.Id == id);
            return res;
        }

        public async Task SaveChangesAsync()
        {
           await _context.SaveChangesAsync();
        }
    }
}
