using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LiveChat.Application.DTOs.Chats;
using LiveChat.Domain.Entities;

namespace LiveChat.Application.Mapping
{
    public class ChatProfile : Profile
    {
        public ChatProfile() {
            CreateMap<Chat, ChatDto>()
             .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name))
             .ForMember(dest => dest.LastMessage, opt => opt.MapFrom(src => src.Messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault()));
        }
    }
}
 