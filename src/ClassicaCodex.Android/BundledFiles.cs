using Android.Content;
using ClassicaCodex.Mac;

namespace ClassicaCodex.Droid;

/// <summary>
/// Copies out the files the shared code expects beside the program - the
/// licence notices and the Myth Network's portraits - because an Android app is
/// an archive and has nothing beside it. Once for each install or update.
/// </summary>
internal static class BundledFiles
{
    private const string Bundled = "beside";

    public static void PutBesideTheApp(Context context)
    {
        try
        {
            var target = AppContext.BaseDirectory;
            var installed = context.PackageManager!.GetPackageInfo(context.PackageName!, 0)!.LastUpdateTime.ToString();
            var stamp = Path.Combine(target, "bundled-files.txt");
            if (File.Exists(stamp) && File.ReadAllText(stamp) == installed) return;

            Copy(context, Bundled, target);
            File.WriteAllText(stamp, installed);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Java.IO.IOException)
        {
            CrashLog.Write(ex, "unpacking the files that come with the app");
        }
    }

    private static void Copy(Context context, string from, string to)
    {
        Directory.CreateDirectory(to);

        foreach (var name in context.Assets!.List(from) ?? Array.Empty<string>())
        {
            var asset = $"{from}/{name}";
            var target = Path.Combine(to, name);

            // An asset folder is only known by having something in it.
            if (context.Assets.List(asset) is { Length: > 0 })
            {
                Copy(context, asset, target);
                continue;
            }

            using var source = context.Assets.Open(asset);
            using var output = File.Create(target);
            source.CopyTo(output);
        }
    }
}
