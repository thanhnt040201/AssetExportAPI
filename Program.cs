using AssetExportAPI;
using BizsDatabase;
using BizsWeb;

var builder = WebApplication.CreateBuilder(args);

// Service
builder.Services.AddScoped<IAssetService, AssetService>();
// Đăng ký HttpClientFactory
builder.Services.AddHttpClient();

// Đăng ký AssetService
builder.Services.AddScoped<IAssetService, AssetService>();
// Bizs config
BizsConfiguration.Init(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("http://localhost:60175", "https://localhost:60175", "http://localhost:5001")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Asset API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

//// 👇 Thêm Middleware check API Key
//app.UseMiddleware<CheckAPIKey>();

app.MapControllers();
app.Run();
