using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LiveChat.Application.DTOs.Messages;
using LiveChat.Domain.Entities;

namespace LiveChat.Application.Mapping
{
    public class MessageProfile : Profile
    {
        public MessageProfile() {
            CreateMap<Message, MessageDto>().ReverseMap();



        }
    }
}
