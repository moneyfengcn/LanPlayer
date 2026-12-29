using LanMusicPlayer.Components;
using LanMusicPlayer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls(builder.Configuration["ASPNETCORE_URLS"] ?? "http://0.0.0.0:8080");

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<MusicLibrary>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapGet("/api/music/{id}", (string id, MusicLibrary library, ILogger<Program> logger) =>
{
    var track = library.FindTrack(id);
    if (track is null || !File.Exists(track.FullPath))
    {
        return Results.NotFound();
    }

    logger.LogInformation("播放音乐: {TrackName}", track.Title);

    var stream = new FileStream(track.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
    return Results.File(stream, track.ContentType, enableRangeProcessing: true);
});

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
