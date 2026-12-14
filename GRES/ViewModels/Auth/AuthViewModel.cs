using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GRES.Services.Lifetime.Crypto;
using GRES.Services.Lifetime.Windows;
using GRES.Views.Auth;

namespace GRES.ViewModels.Auth;

public partial class AuthViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial bool IsVisibleGeneratedButton { get; set; } = true;

    [ObservableProperty]
    public partial bool IsVisibleToken { get; set; } = false;
   
    [ObservableProperty]
    public partial string Token { get; set; } = "";


    [RelayCommand]
    public void GenerateToken()
    {
        var token = CryptografyService.GenerateToken();
        IsVisibleGeneratedButton = false;
        IsVisibleToken = true;
        Token = token;
    }

    [RelayCommand]
    public static async Task ImportProfileFile()
    {
        MainViewModel? mainViewModel = null;
        if(Application.Current is {} application)
            mainViewModel = ((App)application).GetMainViewModel();

        if(mainViewModel is null)
            return;

        var bytes = await mainViewModel.ShowFileDialog();
    }
}
