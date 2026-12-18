using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GRES.Services.Lifetime.Navigation;
using GRES.Services.Lifetime.PlatformServices;


namespace GRES.ViewModels.Auth;

public partial class AuthViewModel : ViewModelBase, INavigator
{

    [ObservableProperty]
    public partial ViewModelBase Page { get; set; } = new AuthCreateAccountViewModel();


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
}
