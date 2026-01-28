using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChat.Domain.Enums;

namespace LiveChat.Domain.Entities
{
    public class Message : BaseEntity
    {
        public int Id { get; set; }

        // ربط الرسالة بالمحادثة
        public int ChatId { get; set; }
        public virtual Chat Chat { get; set; } = null!;

        // الشخص الذي أرسل الرسالة
        public int SenderId { get; set; }
        public virtual User Sender { get; set; } = null!;

        // نوع الرسالة (Enum لسهولة التعامل)
        public MessageType Type { get; set; }

        // المحتوى: نص الرسالة أو مسار الملف (Physical Path or URL)
        [Required]
        public string Content { get; set; } = string.Empty;

        // خاص بالبصمة الصوتية (Voice Recordings)
        // سيساعدك في التحقق من شرط "الحد الأقصى للمدة"
        public int? DurationInSeconds { get; set; }

        // حالة الرسالة (Sent = 1, Seen = 2)
        public MessageStatus Status { get; set; } = MessageStatus.Sent;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
