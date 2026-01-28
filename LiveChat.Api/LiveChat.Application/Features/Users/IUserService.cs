using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Application.DTOs.Users;

namespace LiveChat.Application.Features.Users
{
    public interface IUserService
    {
        Task UpdateUserOnlineStatus(int userId, bool isOnline);
        Task<UserChatProfileDto> GetUserProfile(int userId);
    }
}
