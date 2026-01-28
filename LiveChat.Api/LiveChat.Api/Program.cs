
using LiveChat.Api.Hubs;
using LiveChat.Application.Features.Chats;
using LiveChat.Application.Features.Messages;
using LiveChat.Application.Features.Users;
using LiveChat.Application.Interfaces.Repositories;
using LiveChat.Application.Interfaces.Services;
using LiveChat.Application.Mapping;
using LiveChat.Infrastructure.Persistence.Data;
using LiveChat.Infrastructure.Repositories;
using LiveChat.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LiveChat.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // --- 1. إعدادات قاعدة البيانات (Entity Framework) ---
            builder.Services.AddDbContext<Context>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            // --- 4. تسجيل الـ Repositories (Generic & Specific) ---
            builder.Services.AddScoped(typeof(IGeneralRepository<>), typeof(GeneralRepository<>));
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IChatRepository, ChatRepository>();
            builder.Services.AddScoped<IMessageRepository, MessageRepository>();

            // --- 5. تسجيل الـ Services والـ AutoMapper ---
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IChatService, ChatService>();
            builder.Services.AddScoped<IMessageService, MessageService>();
            builder.Services.AddScoped<IFileStorageService, FileStorageService>();

            builder.Services.AddAutoMapper(typeof(UserProfile));
            builder.Services.AddAutoMapper(typeof(ChatProfile));
            builder.Services.AddAutoMapper(typeof(MessageProfile));

            // --- 6. الخدمات الأساسية ---
            builder.Services.AddControllers();
            builder.Services.AddSignalR();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // --- 7. إعدادات الـ Middleware ---
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // تفعيل الوصول للصور والريكوردات في wwwroot
            app.UseStaticFiles();

            app.UseAuthentication(); // يجب أن تسبق الـ Authorization
            app.UseAuthorization();

            // --- 8. الـ Endpoints والـ Hubs ---
            app.MapControllers();
            app.MapHub<ChatHub>("/chatHub");

            app.Run();
        }
    }
          
}

