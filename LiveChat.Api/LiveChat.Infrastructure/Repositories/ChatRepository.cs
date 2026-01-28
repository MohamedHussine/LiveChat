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
    public class ChatRepository : GeneralRepository<Chat>, IChatRepository
    {
        private readonly Context _context;
        public ChatRepository(Context context) : base(context)
        {
            _context = context;
        }

        public async Task<Chat?> GetActiveChatByUserIdAsync(int userId)
        {
            return await _context.Chats
                .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive);
        }

        public async Task<IEnumerable<Chat>> GetAdminActiveChatsAsync()
        {
            // جلب كل المحادثات النشطة مع بيانات المستخدمين لعرضها في الـ Dashboard
            return await _context.Chats
                .Include(c => c.User)
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Chat?> GetChatWithMessagesAsync(int chatId)
        {
            return await _context.Chats
                .Include(c => c.Messages.OrderBy(m => m.CreatedAt)) // جلب الرسائل مرتبة زمنياً
                .Include(c => c.User)  // جلب بيانات المستخدم المرتبط بالشات
                .Include(c => c.Admin) // جلب بيانات الأدمن المرتبط بالشات
                .FirstOrDefaultAsync(c => c.Id == chatId);
        }

        public async Task<bool> TerminateChatAsync(int chatId)
        {
            var chat = await _context.Chats.FindAsync(chatId);
            if (chat != null)
            {
                chat.IsActive = false;
                return await _context.SaveChangesAsync() > 0;
            }
            return false;
        }

        Task<Chat> IChatRepository.GetAdminActiveChatsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
