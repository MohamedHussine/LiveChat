using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LiveChat.Application.DTOs.Users;
using LiveChat.Application.Interfaces.Repositories;

namespace LiveChat.Application.Features.Users
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepo, IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }

        public async Task UpdateUserOnlineStatus(int userId, bool isOnline)
        {
            var user = await _userRepo.GetById(userId);
            if (user != null)
            {
                user.IsOnline = isOnline;
                user.LastSeen = DateTime.UtcNow;
                await _userRepo.Update(user);
                await _userRepo.SaveChangesAsync();
            }
        }

        public async Task<UserChatProfileDto> GetUserProfile(int userId)
        {
            var user = await _userRepo.GetById(userId);
            return _mapper.Map<UserChatProfileDto>(user);
        }
    }
}
