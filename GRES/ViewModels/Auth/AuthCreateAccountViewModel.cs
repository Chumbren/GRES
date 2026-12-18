using System;
using System.Threading.Tasks;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GRES.Services.Lifetime.Navigation;
using GRES.Services.Lifetime.PlatformServices;
using GRES.Services.PreInitilization.Auth;
using GRES.Services.PreInitilization.Crypto;
using GRES.ViewModels;

namespace GRES.ViewModels.Auth;

public partial class AuthCreateAccountViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Nickname {get; set; } = "";
    
    [ObservableProperty]
    public partial string Key { get; set; } = "";

    [ObservableProperty]
    public partial bool IsGenerateKey { get; set; } = false;

    [RelayCommand]
    private async Task Registration()
    {
        AuthService? authService = GetAuthService();

        if(authService == null)
            return;

        if(string.IsNullOrWhiteSpace(Nickname) || string.IsNullOrEmpty(Nickname))
            return;

        await authService.RegistrationAsync(Nickname, Key);
        Navigate();
    }
    private static AuthService? GetAuthService()
    {
        AuthService? authService = null;
        if(Application.Current is {} application)
            authService = ((App)application).GetPreInitilizationService<AuthService>();
        
        if(authService == null)
            return null;

        return authService;
    }

    private static void Navigate()
    {
        MainViewModel? mainViewModel = GetMainViewModel();
        NavigationService? navigationService = null;
        if(Application.Current is {} application)
            navigationService = ((App)application).GetLifetimeService<NavigationService>();

        if(mainViewModel == null || navigationService == null)
            return;

        navigationService?.Navigate(mainViewModel);
    }

    private static MainViewModel? GetMainViewModel()
    {
        MainViewModel? mainViewModel = null;
        if(Application.Current is {} application)
            mainViewModel = ((App)application).MainViewModel;
        
        if(mainViewModel == null)
            return null;

        return mainViewModel;
    }

    [RelayCommand]
    private void GenerateKey()
    {
        CryptografyKeyService? cryptografyService = null;
        if(Application.Current is {} application)
            cryptografyService = ((App)application).GetPreInitilizationService<CryptografyKeyService>();

        if(cryptografyService is null)
            return;

        var key = cryptografyService.GenerateKey();
        IsGenerateKey = true;
        Key = key;
    }

    [RelayCommand]
    private async Task CopyKeyAsync()
    {
        ClipboardService? clipboardService = null;
        if(Application.Current is {} application)
            clipboardService = ((App)application).GetLifetimeService<ClipboardService>();

        if(clipboardService is null)
            return;
        
        await clipboardService.SaveAsync(Key);
    }
}
