using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using VideoPlatform.Models;
using VideoPlatform.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));
builder.Services.AddSingleton<DataStore>();
builder.Services.AddSingleton<VideoFiles>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

// Tout le dossier Pages/Videos demande d'être connecté.
builder.Services.AddRazorPages(options => options.Conventions.AuthorizeFolder("/Videos"));

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });
builder.Services.AddAuthorization();

// Limite les essais de mot de passe : 20 requêtes par minute et par adresse IP.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("account", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

var french = CultureInfo.GetCultureInfo("fr-FR");
CultureInfo.DefaultThreadCurrentCulture = french;
CultureInfo.DefaultThreadCurrentUICulture = french;

app.Use((context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    return next();
});
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

// Envoie la vidéo à son propriétaire seulement. « Range » permet d'avancer dans la lecture.
app.MapGet("/media/{id:guid}", (Guid id, bool? download, ClaimsPrincipal user, DataStore store, VideoFiles files) =>
{
    if (store.FindVideo(id, user.Id()) is not { } video || files.Open(video) is not { } stream)
        return Results.NotFound();

    return Results.File(stream, video.ContentType,
        fileDownloadName: download == true ? video.Title + video.Extension : null,
        enableRangeProcessing: true);
}).RequireAuthorization();

app.Run();
