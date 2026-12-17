using Android.Content;
using ClassicaCodex.Mac;

namespace ClassicaCodex.Droid;

/// <summary>Opens an email for the reader to finish and send, in whichever app they use for it.</summary>
internal static class DeviceMail
{
    public static bool Write(string address, string subject, string text)
    {
        // From our own screen, so that sending it or Back returns here.
        if (MainActivity.Current is not { } screen) return false;

        var intent = new Intent(Intent.ActionSendto, Android.Net.Uri.Parse("mailto:" + address));
        intent.PutExtra(Intent.ExtraSubject, subject);
        intent.PutExtra(Intent.ExtraText, text);

        try
        {
            screen.StartActivity(intent);
            return true;
        }
        catch (Exception ex) when (ex is ActivityNotFoundException or Java.Lang.SecurityException)
        {
            CrashLog.Write(ex, "opening an email");
            return false;
        }
    }
}
