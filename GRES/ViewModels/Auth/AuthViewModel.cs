using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GRES.Services.Lifetime.PlatformServices;
using GRES.Services.PreInitilization.Crypto;
using GRES.Services.PreInitilization.Network;
using GRES.ViewModels.Home;

namespace GRES.ViewModels.Auth;

public partial class AuthViewModel : ViewModelBase
{
    private string? _address = "NULL";
    private const string QR_CODE_TEXT = "GRESS";
    private const int QR_CODE_PIXELS = 300;

    [ObservableProperty]
    public partial bool IsGenerateKey { get; set; } = false;
   
    [ObservableProperty]
    public partial string Key { get; set; } = "";

    [ObservableProperty]
    public partial string Nickname {get; set; } = "";

    [ObservableProperty]
    public partial Bitmap? QR { get; set; } = null;

    [RelayCommand]
    private void Auth()
    {
        MainViewModel? mainViewModel = null;
        if(Application.Current is {} application)
            mainViewModel = ((App)application).MainViewModel;
        
        if(mainViewModel == null)
            return;
        
        mainViewModel.Page = new HomeViewModel();
    }

    [RelayCommand]
    private void GenerateKey()
    {
        CryptografyService? cryptografyService = null;
        if(Application.Current is {} application)
            cryptografyService = ((App)application).GetPreInitilizationService<CryptografyService>();

        if(cryptografyService is null)
            return;

        var token = cryptografyService.GenerateToken();
        IsGenerateKey = true;
        Key = token;
    }

    [RelayCommand]
    private static async Task ImportProfileFile()
    {
        FileDialogService? dialogService = null;
        if(Application.Current is {} application)
            dialogService = ((App)application).GetLifetimeService<FileDialogService>();

        if(dialogService is null)
            return;
        
        FilePickerFileType sptFilter = new("SecretProfileToken")
        {
            Patterns = ["*.spt"],
            //Позже указазать и сделать тип для файл пикера когда apple будет доступен
            AppleUniformTypeIdentifiers = ["public.data"],
            MimeTypes = ["application/x-spt"]
        };

        var bytes = await dialogService.ShowFileDialog([sptFilter]);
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

    private async Task SetLocalIPAddressAsync()
    {
        NetworkService? networkService = null;
        if(Application.Current is {} application)
            networkService = ((App)application).GetPreInitilizationService<NetworkService>();

        if(networkService is null)
            return;

        _address = await networkService.GetLocalAddressAsync();
    }

    internal async Task CreateQRCodeAsync()
    {
        QRCodeService? qrCodeService = null;
        if(Application.Current is {} application)
            qrCodeService = ((App)application).GetPreInitilizationService<QRCodeService>();

        if(qrCodeService is null)
            return;
        
        await SetLocalIPAddressAsync();

        if(_address == null)
            return;

        QR = GetQRCode(qrCodeService, _address);
    }

    

    private static Bitmap GetQRCode(QRCodeService qrCodeService, string address)
    {        
        var qr = qrCodeService.Create(address, QR_CODE_PIXELS);
        using MemoryStream stream = new(qr);
        var bitmap = new Bitmap(stream);
        
        return bitmap;
    }
}
