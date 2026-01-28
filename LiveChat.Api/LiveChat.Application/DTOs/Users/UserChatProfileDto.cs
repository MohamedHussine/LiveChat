using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiveChat.Application.DTOs.Users
{
    public class UserChatProfileDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int MaxCharacterLimit { get; set; } = 500; // القيد المطلوب في التاسك
        public int MaxVoiceDurationInSeconds { get; set; } = 60; // القيد المطلوب (دقيقة)
    }
}
