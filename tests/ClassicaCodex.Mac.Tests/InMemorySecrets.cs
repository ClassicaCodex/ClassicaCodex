using ClassicaCodex.Mac.Platform;

namespace ClassicaCodex.Mac.Tests;

/// <summary>
/// A place for API keys that lasts as long as the test run, handed to the app
/// the way an iPad or an Android device hands over its own.
/// </summary>
internal sealed class InMemorySecrets : ISecretStore
{
    private readonly Dictionary<(string Service, string Account), string> _items = new();

    public string? Read(string service, string account) => _items.GetValueOrDefault((service, account));

    public bool Write(string service, string account, string? secret)
    {
        if (string.IsNullOrEmpty(secret)) _items.Remove((service, account));
        else _items[(service, account)] = secret;
        return true;
    }
}
