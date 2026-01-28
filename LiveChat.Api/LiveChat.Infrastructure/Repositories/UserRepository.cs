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
    public class UserRepository : GeneralRepository<User>, IUserRepository
    {
        Context _context;
        public UserRepository(Context context) : base(context)
        {
            _context = context;
        }

        public async Task UpdateStatusAsync(int userId, bool isOnline)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.IsOnline = isOnline;
                user.LastSeen = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<User>> GetActiveUsersAsync()
        {
            // جلب المستخدمين المتواجدين حالياً (أونلاين) للأدمن
            return await _context.Users
                .Where(u => u.IsOnline && !u.IsAdmin)
                .ToListAsync();
        }
    }
}
