using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Domain.Entities;

namespace LiveChat.Application.Interfaces.Repositories
{
    public interface IChatRepository : IGeneralRepository<Chat>
    {
        // ميثود لجلب الشات النشط مع الـ Messages بتاعته (Eager Loading)
        Task<Chat?> GetChatWithMessagesAsync(int chatId);
        Task<Chat?> GetActiveChatByUserIdAsync(int userId);
        Task<Chat> GetAdminActiveChatsAsync();
    }
}
