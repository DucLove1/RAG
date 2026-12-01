using DotNetEnv;
using Microsoft.Extensions.Options;
using RAG.Class.Config;
using RAG.Extension.Configuration;
using RAG.Extension.DependencyInjection;
using RAG.Extension.Tracing;

// load environment variables from .env file
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Bỏ SpanId/TraceId/ParentId khỏi scope của mọi dòng log: mỗi request đã có MỘT mã truy vết (RequestId, gắn
// bởi RequestTraceMiddleware), và ba mã Activity in kèm từng dòng chỉ làm log dài gấp đôi mà không thêm gì để lọc.
builder.Logging.Configure(options => options.ActivityTrackingOptions = ActivityTrackingOptions.None);
// Config/*.json: mỗi file một nhóm section, chèn ngay sau appsettings.json nên env var vẫn đè được.
builder.Configuration.AddSplitJsonFiles(builder.Environment);
builder.Configuration.AddEnvironmentVariables();

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Đăng ký bộ mã hóa mở rộng (giúp đọc được các file mã hóa ANSI/Windows cũ)
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

// Toàn bộ stack RAG. Thứ tự đăng ký được khóa bên trong AddRagStack, không phải ở đây.
builder.Services.AddRagStack(builder.Configuration, builder.Environment);

builder.Services.Configure<OpenApiConfig>(builder.Configuration.GetSection(OpenApiConfig.SectionName));
builder.Services.AddOpenApi();

var app = builder.Build();

// Ngoài cùng: gắn mã request vào scope log TRƯỚC exception handler, để cả dòng log lỗi 500 cũng mang mã đó.
app.UseRequestTracing();

// Đặt trước mọi middleware còn lại để bắt được exception của cả chuỗi phía sau.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(pattern: app.Services.GetRequiredService<IOptions<OpenApiConfig>>().Value.RoutePattern);
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
