using System;
using GRES.Services.Lifetime.PlatformServices;
using GRES.ViewModels;

namespace GRES.Services.Lifetime.Navigation;

public class NavigationService(MainViewModel mainViewModel, Platform platform) : ILifetimeService
{
    private readonly INavigator _navigator = mainViewModel;
    public Platform Platform => platform;

    public void Navigate(ViewModelBase viewModel)
    {
        _navigator.Page = viewModel;
    }
}
