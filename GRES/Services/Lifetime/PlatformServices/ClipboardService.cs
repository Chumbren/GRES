using System;
using System.Threading.Tasks;
using Avalonia.Input.Platform;

namespace GRES.Services.Lifetime.PlatformServices;

public class ClipboardService(Platform platform) : ILifetimeService
{
    public Platform Platform => platform;

    public async Task SaveAsync(string text)
    {
        var topLevel = Platform.GetTopLevel();
        if(topLevel == null || topLevel.Clipboard == null)
            return;

        await topLevel.Clipboard.SetTextAsync(text);   
    }
}
