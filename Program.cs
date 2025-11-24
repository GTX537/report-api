using Microsoft.EntityFrameworkCore;
using ReportApi.Models; // 确保引用了这个命名空间

var builder = WebApplication.CreateBuilder(args);

// =============================================================
// 👇 关键修复：这里负责读取 appsettings.json 里的配置
// =============================================================

// 1. 读取你在 JSON 里写的字符串
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. 告诉系统：我要用 SQL Server，连接字符串是上面读到的那个
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// =============================================================

// 配置跨域
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();