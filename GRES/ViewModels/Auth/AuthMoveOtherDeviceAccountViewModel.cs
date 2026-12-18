using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using GRES.Services.PreInitilization.Crypto;
using GRES.Services.PreInitilization.Network;

namespace GRES.ViewModels.Auth;

public partial class AuthMoveOtherDeviceAccountViewModel : ViewModelBase
{
    private const int QR_CODE_PIXELS = 300;
    private string? _address = "NULL";
    
    [ObservableProperty]
    public partial Bitmap? QR { get; set; } = null;

    internal async Task SetQRCodeAsync()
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

    private async Task SetLocalIPAddressAsync()
    {
        NetworkService? networkService = null;
        if(Application.Current is {} application)
            networkService = ((App)application).GetPreInitilizationService<NetworkService>();

        if(networkService is null)
            return;

        _address = await networkService.GetLocalAddressAsync();
    }

}
