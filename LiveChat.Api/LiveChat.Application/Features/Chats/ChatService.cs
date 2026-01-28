using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LiveChat.Application.DTOs.Chats;
using LiveChat.Application.Interfaces.Repositories;
using LiveChat.Domain.Entities;

namespace LiveChat.Application.Features.Chats
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _chatRepo;
        private readonly IMapper _mapper;

        public ChatService(IChatRepository chatRepo, IMapper mapper)
        {
            _chatRepo = chatRepo;
            _mapper = mapper;
        }

        public async Task<ChatDto> CreateOrGetActiveChatAsync(int userId, int adminId)
        {
            // البحث عن شات نشط حالياً لنفس المستخدم لعدم تكرار الغرف
            var existingChat = await _chatRepo.GetActiveChatByUserIdAsync(userId);

            if (existingChat != null)
                return _mapper.Map<ChatDto>(existingChat);

            var newChat = new Chat
            {
                UserId = userId,
                AdminId = adminId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _chatRepo.Add(newChat);
            await _chatRepo.SaveChangesAsync(); // باستخدام الـ Generic Repo

            return _mapper.Map<ChatDto>(newChat);
        }

        public async Task<IEnumerable<ChatDto>> GetActiveChatsForAdminAsync()
        {
            var chats = await _chatRepo.GetAdminActiveChatsAsync();
            return _mapper.Map<IEnumerable<ChatDto>>(chats);
        }
    }
}
