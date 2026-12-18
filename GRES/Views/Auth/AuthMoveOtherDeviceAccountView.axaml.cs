using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using GRES.ViewModels.Auth;

namespace GRES.Views.Auth;

public partial class AuthMoveOtherDeviceAccountView : UserControl
{
    public AuthMoveOtherDeviceAccountView()
    {
        InitializeComponent();
    }

    protected override async void OnLoaded(RoutedEventArgs e)
    {
        if(DataContext is AuthMoveOtherDeviceAccountViewModel vm)
           await vm.SetQRCodeAsync();
    }
}