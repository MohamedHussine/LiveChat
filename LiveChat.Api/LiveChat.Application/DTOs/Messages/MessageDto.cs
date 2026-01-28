using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiveChat.Application.DTOs.Messages
{
    public class MessageDto
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public string Type { get; set; } // Text, Image, Voice
        public int SenderId { get; set; }
        public bool IsSeen { get; set; }
        public int? DurationInSeconds { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
