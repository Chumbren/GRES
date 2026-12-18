using System;
using GRES.Services.Lifetime.Navigation;
using GRES.Services.Lifetime.PlatformServices;
using GRES.Services.Lifetime.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace GRES.Services.Lifetime;

public static class LifetimeRegisterServiceExtention
{
    public static ServiceCollection RegisterLifetime(this ServiceCollection services)
    {
        services.AddSingleton<ClipboardService>();
        services.AddSingleton<NavigationService>();
        services.AddSingleton<FileDialogService>();
        services.AddSingleton<WindowService>();
        return services;
    }
}
