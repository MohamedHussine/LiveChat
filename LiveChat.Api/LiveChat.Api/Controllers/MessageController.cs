using System.Security.Claims;
using AutoMapper;
using LiveChat.Api.Hubs;
using LiveChat.Application.Features.Messages;
using LiveChat.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace LiveChat.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;
        private readonly IFileStorageService _fileService;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly IMapper _mapper;

        public MessageController(
            IMessageService messageService,
            IFileStorageService fileService,
            IHubContext<ChatHub> hubContext,
            IMapper mapper)
        {
            _messageService = messageService;
            _fileService = fileService;
            _hubContext = hubContext;
            _mapper = mapper;
        }
        [HttpPost("send")]
        public async Task<IActionResult> Send([FromForm] SendMessageRequest request)
        {
            // 1. جلب بيانات المستخدم الحالي من التوكن
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("Admin"); // التحقق هل المرسل أدمن؟

            string finalContent = request.Content ?? "";

            // 2. Logic الملفات والتحقق من الريكورد
            if (request.Attachment != null)
            {
                if (request.Type == "Voice" && request.DurationInSeconds > 60) // شرط الدقيقة للبصمة
                    return BadRequest("Voice recording cannot exceed 60 seconds.");

                finalContent = await _fileService.UploadFileAsync(request.Attachment, request.Type);
            }

            // 3. Logic طول النص
            if (request.Type == "Text" && finalContent.Length > 500) // شرط الـ 500 حرف
                return BadRequest("Message is too long (Max 500 chars).");

            // 4. الحفظ في قاعدة البيانات عبر الـ Service
            var messageDto = await _messageService.SendMessageAsync(userId, request, finalContent);

            // 5. إدارة الـ Real-time عبر SignalR
            // إرسال الرسالة فوراً للمجموعة (الأدمن والمستخدم)
            await _hubContext.Clients.Group(request.ChatId.ToString())
                .SendAsync("ReceiveMessage", messageDto);

            // 6. التحقق من شرط الـ 1 Minute Response (قلب التاسك)
            if (isAdmin)
            {
                // إذا المرسل أدمن، استدعِ ميثود في الهب تبدأ العداد
                // ملاحظة: يمكنك استدعاء ميثود الهب مباشرة أو عبر Background Service
                await _hubContext.Clients.Group(request.ChatId.ToString())
                    .SendAsync("StartTimer", request.ChatId);
            }
            else
            {
                // إذا المرسل مستخدم، أوقف العداد عند الأدمن
                await _hubContext.Clients.Group(request.ChatId.ToString())
                    .SendAsync("StopTimer", request.ChatId);
            }

            return Ok(messageDto);
        }

        [HttpPost("mark-seen/{chatId}")]
        public async Task<IActionResult> MarkAsSeen(int chatId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // تحديث الرسائل في قاعدة البيانات (الرسائل التي أرسلها الطرف الآخر ولم أراها بعد)
            await _messageService.MarkMessagesAsSeenAsync(chatId, userId);

            // إبلاغ الطرف الآخر عبر SignalR أنني قرأت رسائله
            // الطرف الآخر سيستلم هذا التنبيه ويحول علامة الصح عنده لزرقاء (Seen)
            await _hubContext.Clients.Group(chatId.ToString())
                .SendAsync("MessagesSeen", new { ChatId = chatId, ViewerId = userId });

            return Ok();
        }
    }
}
