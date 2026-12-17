using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using GRES.Services.Lifetime.Windows;
using GRES.ViewModels;
using GRES.ViewModels.Auth;
namespace GRES.Views.Auth;

public partial class AuthView : UserControl
{
    public AuthView()
    {
        InitializeComponent();
    }

    protected override async void OnLoaded(RoutedEventArgs e)
    {
        if(DataContext is AuthViewModel vm)
           await vm.CreateQRCodeAsync();
    }
}