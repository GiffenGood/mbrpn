using Microsoft.JSInterop;

namespace MBRPN.Web.Services;

/// <summary>Continuous memory: saves/restores the calculator state in localStorage.</summary>
public sealed class PersistenceService(IJSRuntime js)
{
    private const string StorageKey = "mbrpn.state.v1";

    public async Task SaveAsync(string json)
    {
        await js.InvokeVoidAsync("mbrpn.save", StorageKey, json);
    }

    /// <summary>Null when there is no saved state, or no browser (prerendering the shell).</summary>
    public string? Load() =>
        (js as IJSInProcessRuntime)?.Invoke<string?>("mbrpn.load", StorageKey);
}
