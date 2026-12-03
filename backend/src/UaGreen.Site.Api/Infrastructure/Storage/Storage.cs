using Microsoft.Extensions.Options;
using UaGreen.Site.Api.Common;

namespace UaGreen.Site.Api.Infrastructure.Storage;

public sealed class FileStorageOptions
{
    /// Public media root; nginx serves it as `/media/<key>` (a Docker volume in prod).
    public string Root { get; set; } = "data/media";
    /// Job-application CVs. Never served by nginx; streamed to HR through the API.
    public string PrivateRoot { get; set; } = "data/private";
}

/// Plain files on disk. ponytail: MinIO/S3 dropped — the images are no longer
/// publicly pullable and a site with a few hundred photos does not need object
/// storage. Swap this class for an S3 driver if the media ever outgrows one volume.
public sealed class FileStorage
{
    private static readonly Dictionary<string, string> Ext = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = ".jpg", ["image/png"] = ".png", ["image/webp"] = ".webp", ["image/gif"] = ".gif",
        ["image/svg+xml"] = ".svg", ["application/pdf"] = ".pdf",
        ["application/msword"] = ".doc",
        ["application/vnd.openxmlformats-officedocument.wordprocessingml.document"] = ".docx",
    };
    private static readonly Dictionary<string, string> TypeByExt =
        Ext.ToDictionary(kv => kv.Value, kv => kv.Key, StringComparer.OrdinalIgnoreCase);

    public static readonly HashSet<string> ImageTypes = new(StringComparer.OrdinalIgnoreCase)
        { "image/jpeg", "image/png", "image/webp", "image/gif", "image/svg+xml" };
    public static readonly HashSet<string> DocumentTypes = new(StringComparer.OrdinalIgnoreCase)
        { "application/pdf", "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" };

    private readonly string _root;
    private readonly string _private;

    public FileStorage(IOptions<FileStorageOptions> opts, IHostEnvironment env)
    {
        _root = Path.GetFullPath(opts.Value.Root, env.ContentRootPath);
        _private = Path.GetFullPath(opts.Value.PrivateRoot, env.ContentRootPath);
        Directory.CreateDirectory(_root);
        Directory.CreateDirectory(_private);
    }

    /// Do the first bytes (up to 1024) really look like the declared document type? Mirrors
    /// Gospodar's FileMagicByteValidator: a CV it refuses would block the application forever.
    public static bool ContentMatches(string contentType, ReadOnlySpan<byte> head) => contentType switch
    {
        // The PDF header may sit anywhere in the first 1024 bytes (BOM / blank line before it).
        "application/pdf" => head[..Math.Min(head.Length, 1024)].IndexOf("%PDF-"u8) >= 0,
        "application/msword" => head.StartsWith((ReadOnlySpan<byte>)[0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1]),
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => head.StartsWith("PK\u0003\u0004"u8),
        _ => false,
    };

    public static string Url(string key) => "/media/" + key;

    public static string NewKey(string folder, string contentType)
        => $"{folder}/{Guid.NewGuid():N}{(Ext.TryGetValue(contentType, out var e) ? e : "")}";

    public static string ContentTypeFor(string key)
        => TypeByExt.TryGetValue(Path.GetExtension(key), out var t) ? t : "application/octet-stream";

    // ── Public media ──
    public async Task<string> SaveAsync(string folder, string contentType, Stream content, CancellationToken ct)
    {
        var key = NewKey(folder, contentType);
        if (ImageShrink.Handles(contentType))
        {
            using var buf = new MemoryStream();
            await content.CopyToAsync(buf, ct);
            var bytes = buf.ToArray();
            content = new MemoryStream(ImageShrink.Shrink(bytes) ?? bytes);
        }
        await PutAsync(key, content, contentType, ct);
        return key;
    }

    /// Shrink the oversized images already in the media root (imported files, uploads from
    /// before the shrink), parking each original under the private root first. Reads only the
    /// header of a file that already fits, so it is cheap to run on every boot.
    public int ShrinkExisting(ILogger log, CancellationToken ct)
    {
        var done = 0;
        foreach (var path in Directory.EnumerateFiles(_root, "*", SearchOption.AllDirectories))
        {
            if (ct.IsCancellationRequested) break;
            if (!ImageShrink.Handles(ContentTypeFor(path)) && !path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)) continue;
            try
            {
                var bytes = File.ReadAllBytes(path);
                if (ImageShrink.Shrink(bytes) is not { } small) continue;
                var backup = Path.Combine(_private, "originals", Path.GetRelativePath(_root, path));
                Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
                if (!File.Exists(backup)) File.Copy(path, backup);
                File.WriteAllBytes(path, small);
                done++;
                log.LogInformation("Media: {File} {Before} → {After} KB", Path.GetRelativePath(_root, path), bytes.Length / 1024, small.Length / 1024);
            }
            catch (Exception ex)
            {
                log.LogWarning(ex, "Media: could not shrink {File}", path);
            }
        }
        return done;
    }

    /// Write at an exact key (the Weblium import keeps the original file names).
    public async Task PutAsync(string key, Stream content, string contentType, CancellationToken ct)
        => await WriteAsync(Resolve(_root, key), content, ct);

    public Task<bool> ExistsAsync(string key, CancellationToken ct) => Task.FromResult(File.Exists(Resolve(_root, key)));

    public void Delete(string key)
    {
        var path = Resolve(_root, key);
        if (File.Exists(path)) File.Delete(path);
    }

    // ── Private files (CVs) ──
    public async Task<string> SavePrivateAsync(string folder, string contentType, Stream content, CancellationToken ct)
    {
        var key = NewKey(folder, contentType);
        await WriteAsync(Resolve(_private, key), content, ct);
        return key;
    }

    public Stream? OpenPrivate(string key)
    {
        var path = Resolve(_private, key);
        return File.Exists(path) ? File.OpenRead(path) : null;
    }

    public void DeletePrivate(string key)
    {
        var path = Resolve(_private, key);
        if (File.Exists(path)) File.Delete(path);
    }

    private static async Task WriteAsync(string path, Stream content, CancellationToken ct)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await using var fs = File.Create(path);
        await content.CopyToAsync(fs, ct);
    }

    /// Keys come from the DB or the admin; never let one escape the root.
    private static string Resolve(string root, string key)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Contains("..") || Path.IsPathRooted(key))
            throw ProblemException.BadRequest("Bad file key");
        var full = Path.GetFullPath(Path.Combine(root, key));
        if (!full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw ProblemException.BadRequest("Bad file key");
        return full;
    }
}
