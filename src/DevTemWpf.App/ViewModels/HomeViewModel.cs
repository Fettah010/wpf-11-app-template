using CommunityToolkit.Mvvm.ComponentModel;
using DevTemWpf.App.Resources;

namespace DevTemWpf.App.ViewModels;

/// <summary>Home page ViewModel.</summary>
public sealed partial class HomeViewModel : NavigationAwareViewModel
{
    [ObservableProperty]
    private string headline = Strings.Home_Title;

    [ObservableProperty]
    private string subline = Strings.Home_Subtitle;
}
