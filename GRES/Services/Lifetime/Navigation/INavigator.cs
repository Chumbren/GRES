using System;
using GRES.ViewModels;

namespace GRES.Services.Lifetime.Navigation;

public interface INavigator
{
    ViewModelBase Page { get; set; }
}
