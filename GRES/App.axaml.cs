using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using GRES.Services.Lifetime;
using GRES.Services.Lifetime.Navigation;
using GRES.Services.Lifetime.PlatformServices;
using GRES.Services.Lifetime.Windows;
using GRES.Services.PreInitilization;
using GRES.Services.PreInitilization.Crypto;
using GRES.ViewModels;
using GRES.Views;
using Microsoft.Extensions.DependencyInjection;

namespace GRES;

public partial class App : Application
{
    private ServiceProvider? _preInitilizationServiceProvider = null;
    private ServiceProvider? _lifetimeServiceProvider = null;

    public Platform? Platform {get; private set;} = null; 
    public MainViewModel? MainViewModel {get; private set;} = null; 

    public override void Initialize()
    {
        _preInitilizationServiceProvider = InjectionPreInitilizationServices();

        AvaloniaXamlLoader.Load(this);
        #if DEBUG
             this.AttachDeveloperTools();
        #endif
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Platform = GetDesktopPlatform(desktop);
              
            MainWindow window = new();
            WindowService windowService = new(Platform, window);
            MainViewModel = new MainViewModel(Platform, windowService);
            window.DataContext = MainViewModel;
            desktop.MainWindow = window;
            
            desktop.Exit += DestroyServiceProviders;
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactoryApplicationLifetime)
        {
            singleViewFactoryApplicationLifetime.MainViewFactory = () => new MainView { DataContext = null };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            Platform = GetMobilePlatform(singleViewPlatform);
            MainViewModel = new MainViewModel(Platform, null);
            singleViewPlatform.MainView = GetMobileView(singleViewPlatform, MainViewModel);
        }
        
        _lifetimeServiceProvider = InjectionLifetimeServices();    

        base.OnFrameworkInitializationCompleted();
    }

    private static Platform GetDesktopPlatform(IClassicDesktopStyleApplicationLifetime desktop)
    {
        OS? os = null;
        TypePlatform typePlatform = TypePlatform.Desktop;
        if(OperatingSystem.IsWindows())
            os = OS.Android;
        else if(OperatingSystem.IsLinux())
            os = OS.Linux;
        else if(OperatingSystem.IsMacOS()) 
            os = OS.MacOS;
        
        if(os == null)
            throw new PlatformNotSupportedException("ОС не поддерживается");
        
        var platform = new Platform(typePlatform, (OS)os, desktop);
        return platform;
    }

    private static MainView GetMobileView(ISingleViewApplicationLifetime singleViewPlatform, MainViewModel vm)
    {
        return new MainView
        {
            DataContext = vm
        };
    }

    private static Platform GetMobilePlatform(ISingleViewApplicationLifetime singleViewApplication)
    {
        OS? os = null;
        TypePlatform typePlatform = TypePlatform.Mobile;
        if(OperatingSystem.IsAndroid())
            os = OS.Android;
        else if(OperatingSystem.IsIOS())
            os = OS.IOS;
        
        if(os == null)
            throw new ArgumentNullException(nameof(singleViewApplication), "ОС не поддерживается");
        
        var platform = new Platform(typePlatform, (OS)os, singleViewApplication);
        return platform;
    }

    private static ServiceProvider InjectionPreInitilizationServices()
    {
        var services = new ServiceCollection();
        services.RegisterPreInitilization();
        return services.BuildServiceProvider();
    }

    private ServiceProvider? InjectionLifetimeServices()
    {
        ServiceProvider? provider = null;
        if(Platform != null && MainViewModel != null)
        {
            var services = new ServiceCollection();
            services.AddSingleton(Platform);
            services.AddSingleton(MainViewModel);
            services.AddSingleton<INavigator>(MainViewModel);
            services.RegisterLifetime();
            provider = services.BuildServiceProvider();            
        }

        return provider;
    }


    internal TLifetime? GetLifetimeService<TLifetime>() 
        where TLifetime : ILifetimeService
    {
        if(_lifetimeServiceProvider == null)
            return default;

        return _lifetimeServiceProvider.GetService<TLifetime>();
    }


    internal TPreInitilization? GetPreInitilizationService<TPreInitilization>() 
        where TPreInitilization : IPreInitilizationService
    {
        if(_preInitilizationServiceProvider == null)
            return default;

        return _preInitilizationServiceProvider.GetService<TPreInitilization>();
    }


    private void DestroyServiceProviders(object? sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        _preInitilizationServiceProvider?.Dispose();
        _lifetimeServiceProvider?.Dispose();
    }
}