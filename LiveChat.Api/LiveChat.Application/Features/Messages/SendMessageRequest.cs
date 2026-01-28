using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace LiveChat.Application.Features.Messages
{
    public class SendMessageRequest
    {
        public int ChatId { get; set; }
        public string? Content { get; set; } // النص في حالة الرسالة النصية
        public string Type { get; set; } // "Text", "Image", "File", "Voice"
        public int? DurationInSeconds { get; set; } // خاص بالـ Voice فقط
        public IFormFile? Attachment { get; set; } // خاص بالملفات والصور
    }
}
