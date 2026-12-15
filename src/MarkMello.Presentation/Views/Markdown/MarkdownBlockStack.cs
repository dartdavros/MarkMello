using Avalonia;
using Avalonia.Controls;
using MarkMello.Domain;

namespace MarkMello.Presentation.Views.Markdown;

internal sealed class MarkdownBlockStack : StackPanel
{
    internal static readonly StyledProperty<double> ColumnWidthProperty =
        AvaloniaProperty.Register<MarkdownBlockStack, double>(
            nameof(ColumnWidth), ReadingPreferences.MediumContentWidth);

    internal static readonly StyledProperty<double> WideTableRightInsetProperty =
        AvaloniaProperty.Register<MarkdownBlockStack, double>(nameof(WideTableRightInset));

    static MarkdownBlockStack()
    {
        AffectsMeasure<MarkdownBlockStack>(ColumnWidthProperty, WideTableRightInsetProperty);
    }

    public double ColumnWidth
    {
        get => GetValue(ColumnWidthProperty);
        set => SetValue(ColumnWidthProperty, value);
    }

    public double WideTableRightInset
    {
        get => GetValue(WideTableRightInsetProperty);
        set => SetValue(WideTableRightInsetProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var columnWidth = Math.Min(availableSize.Width, ColumnWidth);
        var width = 0.0;
        var height = 0.0;

        foreach (var child in Children)
        {
            var blockWidth = GetBlockWidth(child, availableSize.Width, columnWidth);
            child.Measure(new Size(blockWidth, double.PositiveInfinity));
            width = blockWidth > columnWidth && double.IsFinite(availableSize.Width)
                ? availableSize.Width
                : Math.Max(width, child.DesiredSize.Width);
            height += child.DesiredSize.Height;
        }

        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var columnWidth = Math.Min(finalSize.Width, ColumnWidth);
        var y = 0.0;

        foreach (var child in Children)
        {
            var width = GetBlockWidth(child, finalSize.Width, columnWidth);
            var x = width > columnWidth ? 0 : (finalSize.Width - columnWidth) / 2;
            var height = child.DesiredSize.Height;
            child.Arrange(new Rect(x, y, width, height));
            y += height;
        }

        return finalSize;
    }

    private double GetBlockWidth(Control child, double availableWidth, double columnWidth)
        => child is Border { Child: MarkdownTableScrollViewer }
            ? Math.Max(columnWidth, availableWidth - WideTableRightInset)
            : columnWidth;
}
