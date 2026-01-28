using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Application.DTOs.Messages;

namespace LiveChat.Application.DTOs.Chats
{
    public class ChatDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public bool IsActive { get; set; }
        public MessageDto LastMessage { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
