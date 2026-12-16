using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace GRES.Services.Lifetime.PlatformServices;

public class Platform(in TypePlatform type, in OS os, IApplicationLifetime lifetime)
{
    private readonly IApplicationLifetime _lifetime = lifetime;
    public readonly OS OS = os;
    public readonly TypePlatform Type = type;
    
    private bool TryGetDesktop(out IClassicDesktopStyleApplicationLifetime? lifetime)
    {
        if(_lifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            lifetime = desktop;
            return true;
        }

        lifetime = null;
        return false;
    }

    private bool TryGetSingleViewApp(out ISingleViewApplicationLifetime? lifetime)
    {
        if(_lifetime is ISingleViewApplicationLifetime single)
        {
            lifetime = single;
            return true;
        }

        lifetime = null;
        return false;
    }

    public TopLevel? GetTopLevel()
    {
        Visual? visual = null;
        if(TryGetDesktop(out IClassicDesktopStyleApplicationLifetime? desktop))
            visual = desktop?.MainWindow;
        else if(TryGetSingleViewApp(out ISingleViewApplicationLifetime? single))
            visual = single?.MainView;

        var topLevel = TopLevel.GetTopLevel(visual);
        return topLevel; 
    }
}
