using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Domain.Entities;

namespace LiveChat.Application.Interfaces.Repositories
{
    public interface IMessageRepository : IGeneralRepository<Message>
    {
        // ميثود لتحديث حالة Seen لمجموعة رسائل مرة واحدة
        Task MarkAsSeenAsync(int chatId, int receiverId);
        Task<IEnumerable<Message>> GetUnreadMessages(int chatId, int userId);

    } 
}
