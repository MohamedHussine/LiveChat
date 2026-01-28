using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LiveChat.Application.DTOs.Users;
using LiveChat.Domain.Entities;

namespace LiveChat.Application.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile() {


            CreateMap<User, UserChatProfileDto>();
            CreateMap<User, UserStatusDto>();

        }
    }
}
