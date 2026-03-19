using ITPRFBACKEND.Models;
using ITPRFBACKEND.Services;
using ITPRFBACKEND.UserModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ITPRFBACKEND.Services.Email_Services;

using System;
using ITPRFBACKEND.Services.Notification;
using ITPRFBACKEND.Services.Notif;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ItprfContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<CrudDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("UserTableConnection")));


builder.Services.Configure<EmailSettings>(
        builder.Configuration.GetSection("EmailSettings")
    );

// SERVICES
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddScoped<IITPRFServices, ITPRFServices>();
builder.Services.AddScoped<IUserServices, UserServices>();
builder.Services.AddSingleton<INotifService, NotifService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===== Add Authentication =====
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/User/Login"; // redirect path if not authenticated
        options.ExpireTimeSpan = TimeSpan.Zero;
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ===== Use Authentication BEFORE Authorization =====
app.UseAuthentication();
app.UseAuthorization();


app.UseWebSockets( new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromMinutes(2)
});

app.MapControllers();

app.Run();
