using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LiveChat.Application.DTOs.Messages;
using LiveChat.Application.Interfaces.Repositories;
using LiveChat.Domain.Entities;
using LiveChat.Domain.Enums;

namespace LiveChat.Application.Features.Messages
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepo;
        private readonly IMapper _mapper;

        public MessageService(IMessageRepository messageRepo, IMapper mapper)
        {
            _messageRepo = messageRepo;
            _mapper = mapper;
        }

        // لاحظ الترتيب: userId ثم request ثم finalContent
        public async Task<MessageDto> SendMessageAsync(int userId, SendMessageRequest request, string finalContent)
        {
            // تم نقل شرط الـ 500 حرف هنا أو في الكنترولر (الأفضل هنا كـ Business Logic)
            if (request.Type == "Text" && finalContent.Length > 500)
                throw new Exception("Message exceeds 500 characters.");

            var message = new Message
            {
                ChatId = request.ChatId, // نأخذه من الـ request
                SenderId = userId,
                Content = finalContent, // نستخدم المحتوى النهائي (سواء نص أو رابط ملف)
                Type = Enum.Parse<MessageType>(request.Type),
                DurationInSeconds = request.DurationInSeconds,
                CreatedAt = DateTime.UtcNow,
                Status = MessageStatus.Sent

            };

            await _messageRepo.Add(message);
            await _messageRepo.SaveChangesAsync();

            return _mapper.Map<MessageDto>(message);
        }

        public async Task MarkMessagesAsSeenAsync(int chatId, int userId)
        {
            // جلب كل الرسائل في هذا الشات التي لم يرسلها المستخدم الحالي ( userId) 
            // وحالتها لا تزال Sent
            var unreadMessages = await _messageRepo.GetUnreadMessages(chatId, userId);

            foreach (var msg in unreadMessages)
            {
                msg.Status = MessageStatus.Seen;
            }

            await _messageRepo.SaveChangesAsync();
        }
    }
}
