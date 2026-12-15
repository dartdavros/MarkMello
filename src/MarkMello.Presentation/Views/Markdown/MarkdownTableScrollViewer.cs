using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace MarkMello.Presentation.Views.Markdown;

internal sealed class MarkdownTableScrollViewer : ScrollViewer
{
    private const double MinimumColumnWidth = 96;
    private readonly Grid _table;

    public MarkdownTableScrollViewer(Grid table)
    {
        _table = table;
        _table.MinWidth = table.ColumnDefinitions.Count * MinimumColumnWidth;
        Content = table;
        HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
        VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
        AllowAutoHide = false;
    }

    protected override Type StyleKeyOverride => typeof(ScrollViewer);

    protected override Size MeasureOverride(Size availableSize)
    {
        // A horizontal ScrollViewer measures its content with infinite width.
        // Set the grid width first so star columns wrap within the viewport or
        // use the minimum column width when there are too many to fit.
        _table.Width = double.IsFinite(availableSize.Width)
            ? Math.Max(availableSize.Width, _table.MinWidth)
            : double.NaN;

        return base.MeasureOverride(availableSize);
    }
}
