using LiveChat.Application.Features.Chats;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LiveChat.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost("start")]
        public async Task<IActionResult> StartChat([FromBody] CreateChatRequest request)
        {
            // في الواقع، الـ AdminId ممكن يتحدد ديناميكياً أو يكون ثابت حالياً
            int defaultAdminId = 1;
            var chat = await _chatService.CreateOrGetActiveChatAsync(request.UserId, defaultAdminId);
            return Ok(chat);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveChats()
        {
            var chats = await _chatService.GetActiveChatsForAdminAsync();
            return Ok(chats);
        }
    }
}
