using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Domain.Entities;

namespace LiveChat.Application.Interfaces.Repositories
{
    public interface IUserRepository : IGeneralRepository<User>
    {
        // هنا نضع فقط الـ Logic الخاص بالـ User وليس الـ CRUD العادي
        Task UpdateStatusAsync(int userId, bool isOnline);
        Task<IEnumerable<User>> GetActiveUsersAsync();
    }
}
