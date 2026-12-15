using Android.Content;
using Android.Security.Keystore;
using ClassicaCodex.Mac;
using ClassicaCodex.Mac.Platform;
using Java.Security;
using Javax.Crypto;
using Javax.Crypto.Spec;

namespace ClassicaCodex.Droid;

/// <summary>
/// The API keys, encrypted with a key that Android's Keystore makes and never
/// gives out: the app can ask for something to be encrypted or read, and cannot
/// see the key that does it. What is stored is therefore no use on another
/// device, which is what the iPad's keychain items promise too.
/// </summary>
internal sealed class DeviceKeystore(Context context) : ISecretStore
{
    private const string Provider = "AndroidKeyStore";
    private const string Alias = "ClassicaCodex.ApiKeys";
    private const string Method = "AES/GCM/NoPadding";
    private const int TagBits = 128;
    private const int NonceLength = 12;

    private ISharedPreferences Stored => context.GetSharedPreferences("api-keys", FileCreationMode.Private)!;

    public string? Read(string service, string account)
    {
        if (Stored.GetString(Name(service, account), null) is not { } text) return null;

        try
        {
            var bytes = Convert.FromBase64String(text);
            var cipher = Cipher.GetInstance(Method)!;
            cipher.Init(CipherMode.DecryptMode, Key(), new GCMParameterSpec(TagBits, bytes, 0, NonceLength));
            return System.Text.Encoding.UTF8.GetString(cipher.DoFinal(bytes, NonceLength, bytes.Length - NonceLength)!);
        }
        catch (Exception ex) when (ex is GeneralSecurityException or FormatException)
        {
            CrashLog.Write(ex, "reading an API key");
            return null;
        }
    }

    public bool Write(string service, string account, string? secret)
    {
        using var edit = Stored.Edit()!;
        if (string.IsNullOrEmpty(secret)) return edit.Remove(Name(service, account))!.Commit();

        try
        {
            var cipher = Cipher.GetInstance(Method)!;
            cipher.Init(CipherMode.EncryptMode, Key());
            var nonce = cipher.GetIV()!;
            var hidden = cipher.DoFinal(System.Text.Encoding.UTF8.GetBytes(secret))!;
            return edit.PutString(Name(service, account), Convert.ToBase64String(nonce.Concat(hidden).ToArray()))!.Commit();
        }
        catch (GeneralSecurityException ex)
        {
            CrashLog.Write(ex, "storing an API key");
            return false;
        }
    }

    private static string Name(string service, string account) => $"{service}/{account}";

    private static IKey Key()
    {
        var store = KeyStore.GetInstance(Provider)!;
        store.Load(null);
        if (store.GetKey(Alias, null) is { } existing) return existing;

        var maker = KeyGenerator.GetInstance(KeyProperties.KeyAlgorithmAes, Provider)!;
        maker.Init(new KeyGenParameterSpec.Builder(Alias, KeyStorePurpose.Encrypt | KeyStorePurpose.Decrypt)
            .SetBlockModes(KeyProperties.BlockModeGcm)!
            .SetEncryptionPaddings(KeyProperties.EncryptionPaddingNone)!
            .Build());
        return maker.GenerateKey()!;
    }
}
