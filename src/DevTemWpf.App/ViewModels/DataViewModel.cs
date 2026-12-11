using CommunityToolkit.Mvvm.ComponentModel;

namespace DevTemWpf.App.ViewModels;

/// <summary>Data gallery page: editable grid, tree, and time input (1.3.0).</summary>
public sealed partial class DataViewModel : NavigationAwareViewModel
{
    public DataViewModel(DataGridViewModel grid, DataTreeViewModel tree, TimeEditorViewModel time)
    {
        Grid = grid;
        Tree = tree;
        Time = time;
    }

    public DataGridViewModel Grid { get; }

    public DataTreeViewModel Tree { get; }

    public TimeEditorViewModel Time { get; }

    // No grid reload on navigation (see above); tree expansion is re-applied
    // so a restart or a fresh page instance restores the persisted state.
    public override async Task OnNavigatedToAsync()
    {
        await Tree.LoadExpandedAsync().ConfigureAwait(true);
    }

    public override Task OnNavigatedFromAsync() => Tree.SaveExpandedAsync();
}
