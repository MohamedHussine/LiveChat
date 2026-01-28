using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Application.DTOs.Messages;

namespace LiveChat.Application.Features.Messages
{
    public interface IMessageService
    {
        Task<MessageDto> SendMessageAsync(int userId, SendMessageRequest request, string finalContent);
        Task MarkMessagesAsSeenAsync(int chatId, int userId);
    }
}
