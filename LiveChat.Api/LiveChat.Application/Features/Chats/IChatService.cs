using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Application.DTOs.Chats;

namespace LiveChat.Application.Features.Chats
{
    public interface IChatService
    {
        Task<ChatDto> CreateOrGetActiveChatAsync(int userId, int adminId);
        Task<IEnumerable<ChatDto>> GetActiveChatsForAdminAsync();
    }
}
