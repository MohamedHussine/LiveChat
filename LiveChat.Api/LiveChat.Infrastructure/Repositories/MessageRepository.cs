using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Application.Interfaces.Repositories;
using LiveChat.Domain.Entities;
using LiveChat.Domain.Enums;
using LiveChat.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace LiveChat.Infrastructure.Repositories
{
    public class MessageRepository : GeneralRepository<Message>, IMessageRepository
    {
        Context _context;
        public MessageRepository(Context context) : base(context)
        {
            _context = context;
        }

        public async Task MarkAsSeenAsync(int chatId, int receiverId)
        {
            // تحديث كل الرسائل المرسلة لهذا المستخدم في هذا الشات لتصبح "Seen"
            var messages = await _context.Messages
                .Where(m => m.ChatId == chatId && m.SenderId != receiverId && m.Status == MessageStatus.Sent)
                .ToListAsync();

            foreach (var msg in messages)
            {
                msg.Status = MessageStatus.Seen;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Message>> GetChatHistoryAsync(int chatId)
        {
            return await _context.Messages
                .Where(m => m.ChatId == chatId)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();
        }
        public async Task<IEnumerable<Message>> GetUnreadMessages(int chatId, int userId)
        {
            return await _context.Messages
                .Where(m => m.ChatId == chatId &&
                            m.SenderId != userId && // الرسائل التي ليست من صنعي
                            m.Status == MessageStatus.Sent)
                .ToListAsync();
        }
    }
}
