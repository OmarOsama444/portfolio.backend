using Api.Extensions;
using Api.Middleware;
using Application;
using Infrastructure;
using Presentation;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddApplication();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddPresentation();
builder.Services.AddAdminAuth(builder.Configuration, builder.Environment);
builder.Services.AddHttpContextAccessor();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}
await app.AddMigrations();
await app.SeedData();

app.UseMiddleware<ExceptionLocalizationMiddleware>();
app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();   // the built Angular app in wwwroot
app.UseUploads();       // /uploads/* from the uploads folder
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.MapFallback("/api/{**rest}", () => Results.NotFound()); // unknown API routes must not return index.html
app.MapFallbackToFile("index.html");                         // Angular client-side routes (/work/x, /admin)
app.Run();

public partial class Program;
