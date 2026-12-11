using CommunityToolkit.Mvvm.ComponentModel;
using Wpf.Ui.Abstractions.Controls;

namespace DevTemWpf.App.ViewModels;

/// <summary>
/// Base for page view models: implements <see cref="INavigationAware"/> so
/// pages only override the hooks that need work instead of declaring the
/// no-op pair on every view model.
/// </summary>
public abstract class NavigationAwareViewModel : ObservableObject, INavigationAware
{
    /// <inheritdoc />
    public virtual Task OnNavigatedToAsync() => Task.CompletedTask;

    /// <inheritdoc />
    public virtual Task OnNavigatedFromAsync() => Task.CompletedTask;
}
