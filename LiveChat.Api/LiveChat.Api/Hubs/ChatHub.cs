using System.Text.RegularExpressions;
using LiveChat.Application.Interfaces.Repositories;
using LiveChat.Infrastructure.Persistence.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace LiveChat.Api.Hubs
{
    [Authorize] // لضمان أن المسجلين فقط يستخدمون الشات
    public class ChatHub : Hub
    {
        private readonly IChatRepository _chatRepo;
        private readonly IUserRepository _userRepo;

        public ChatHub(IChatRepository chatRepo, IUserRepository userRepo)
        {
            _chatRepo = chatRepo;
            _userRepo = userRepo;
        }

        // يتم استدعاؤها تلقائياً عند فتح المستخدم للصفحة
        public override async Task OnConnectedAsync()
        {
            var userId = int.Parse(Context.UserIdentifier); // سحب الـ ID من الـ JWT
            await _userRepo.UpdateStatusAsync(userId, true); // تحديثه كـ Online

            // إبلاغ الجميع (خاصة الأدمن) أن هذا المستخدم متاح حالياً
            await Clients.Others.SendAsync("UserStatusChanged", userId, true);

            await base.OnConnectedAsync();
        }

        // ميثود يطلبها الكلاينت للانضمام لغرفة محادثة معينة
        public async Task JoinChat(int chatId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, chatId.ToString());
        }

        // يتم استدعاؤها عند إغلاق المتصفح أو انقطاع النت
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = int.Parse(Context.UserIdentifier);
            await _userRepo.UpdateStatusAsync(userId, false); // تحديثه كـ Offline

            await Clients.Others.SendAsync("UserStatusChanged", userId, false);
            await base.OnDisconnectedAsync(exception);
        }
    }
}
