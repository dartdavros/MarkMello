using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using MarkMello.Domain.Workspace;
using MarkMello.Presentation.ViewModels;

namespace MarkMello.Presentation.Views;

public partial class MainWindow
{
    public static Thickness SidebarSplitterBelowTabsMargin { get; } = new(-4, TabStripView.StripHeight, -4, 0);

    private WorkspaceViewModel? _sidebarWorkspace;
    private SidebarSlide? _fileSidebarSlide;

    private void SyncSidebarColumn()
    {
        if (SidebarLayout is not { ColumnDefinitions: { Count: > 0 } columns })
        {
            return;
        }

        var workspace = _viewModel.Workspace;
        var animate = IsVisible && workspace is not null && ReferenceEquals(workspace, _sidebarWorkspace);
        _sidebarWorkspace = workspace;

        _fileSidebarSlide ??= new SidebarSlide(columns[0], SidebarViewport, SidebarHost, FileSidebarSplitter);
        var (_, width) = CalculateSidebarColumn(true, _viewModel.SidebarWidth);
        _fileSidebarSlide.Update(_viewModel.SidebarContent, width.Value, WorkspaceSidebarWidth.Minimum, animate);
    }

    private void StopSidebarAnimations()
    {
        _fileSidebarSlide?.Stop();
        _leftOutlineSlide?.Stop();
    }

    internal static (double MinWidth, GridLength Width) CalculateSidebarColumn(bool showsSidebar, double sidebarWidth)
        => showsSidebar
            ? (WorkspaceSidebarWidth.Minimum, new GridLength(WorkspaceSidebarWidth.Normalize(sidebarWidth)))
            : (0d, new GridLength(0));

    private async void OnSidebarSplitterDragCompleted(object? sender, VectorEventArgs e)
    {
        try
        {
            if (SidebarLayout is { ColumnDefinitions: { Count: > 0 } columns })
            {
                _viewModel.SidebarWidth = WorkspaceSidebarWidth.Normalize(columns[0].Width.Value);
            }

            await _viewModel.PersistSidebarWidthAsync();
        }
        catch
        {
            // Не сохранили ширину — не повод ронять окно.
        }
    }
}
