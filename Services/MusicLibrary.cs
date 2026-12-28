using System.Security.Cryptography;
using System.Text;

namespace LanMusicPlayer.Services;

public sealed class MusicLibrary
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".aac", ".flac", ".m4a", ".mp3",".wav", ".wma"
    };

    private readonly string musicPath;
    private readonly object sync = new();
    private Dictionary<string, MusicTrack> tracksById = new(StringComparer.Ordinal);

    public MusicLibrary(IConfiguration configuration)
    {
        var configuredPath = configuration["MusicPath"];
        if (string.IsNullOrWhiteSpace(configuredPath))
        {
            throw new InvalidOperationException("Configure MusicPath in appsettings.json.");
        }

        musicPath = Path.GetFullPath(configuredPath);
    }

    public IReadOnlyList<MusicTrack> GetTracks()
    {
        var tracks = Directory.EnumerateFiles(musicPath, "*", SearchOption.AllDirectories)
            .Where(path => SupportedExtensions.Contains(Path.GetExtension(path)))
            .Select(CreateTrack)
            .OrderBy(track => track.Title, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        lock (sync)
        {
            tracksById = tracks.ToDictionary(track => track.Id, StringComparer.Ordinal);
        }

        return tracks;
    }

    public MusicTrack? FindTrack(string id)
    {
        lock (sync)
        {
            return tracksById.TryGetValue(id, out var track) ? track : null;
        }
    }

    private MusicTrack CreateTrack(string fullPath)
    {
        var relativePath = Path.GetRelativePath(musicPath, fullPath);
        var id = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(relativePath)));
        var extension = Path.GetExtension(fullPath);
        return new MusicTrack(
            id,
            Path.GetFileNameWithoutExtension(fullPath),
            extension.TrimStart('.').ToUpperInvariant(),
            fullPath,
            GetContentType(extension));
    }

    private static string GetContentType(string extension) =>
        extension.ToLowerInvariant() switch
        {
            ".aac" => "audio/aac",
            ".flac" => "audio/flac",
            ".m4a" => "audio/mp4",
            ".mp3" => "audio/mpeg",
            ".oga" or ".ogg" => "audio/ogg",
            ".opus" => "audio/opus",
            ".wav" => "audio/wav",
            ".wma" => "audio/x-ms-wma",
            _ => "application/octet-stream"
        };
}

public sealed record MusicTrack(
    string Id,
    string Title,
    string Format,
    string FullPath,
    string ContentType)
{
    public string StreamUrl => $"/api/music/{Id}";
}
