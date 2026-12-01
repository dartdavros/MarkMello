using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace MarkMello.Presentation.Controls;

public sealed class ActiveTabChrome : Control
{
    public const double LowerRadius = 10;
    private const double UpperRadius = LowerRadius;
    private const double StrokeInset = 0.5;

    public static readonly StyledProperty<IBrush?> FillProperty =
        AvaloniaProperty.Register<ActiveTabChrome, IBrush?>(nameof(Fill));

    public static readonly StyledProperty<IBrush?> StrokeProperty =
        AvaloniaProperty.Register<ActiveTabChrome, IBrush?>(nameof(Stroke));

    static ActiveTabChrome() => AffectsRender<ActiveTabChrome>(FillProperty, StrokeProperty);

    public IBrush? Fill
    {
        get => GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    public IBrush? Stroke
    {
        get => GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        var bottom = Bounds.Height;
        var rightEdge = Bounds.Width;
        if (bottom < UpperRadius + LowerRadius || rightEdge < 2 * (UpperRadius + LowerRadius))
        {
            return;
        }

        var left = LowerRadius + StrokeInset;
        var right = rightEdge - left;
        var lowerArc = new Size(LowerRadius, LowerRadius);
        var upperArc = new Size(UpperRadius, UpperRadius);
        var top = StrokeInset;
        var lowerStart = bottom - LowerRadius;
        var upperEnd = top + UpperRadius;
        var outline = new StreamGeometry();
        using (var path = outline.Open())
        {
            path.BeginFigure(new Point(left - LowerRadius, bottom), isFilled: true);
            path.ArcTo(new Point(left, lowerStart), lowerArc, 0, false, SweepDirection.CounterClockwise);
            path.LineTo(new Point(left, upperEnd));
            path.ArcTo(new Point(left + UpperRadius, top), upperArc, 0, false, SweepDirection.Clockwise);
            path.LineTo(new Point(right - UpperRadius, top));
            path.ArcTo(new Point(right, upperEnd), upperArc, 0, false, SweepDirection.Clockwise);
            path.LineTo(new Point(right, lowerStart));
            path.ArcTo(new Point(right + LowerRadius, bottom), lowerArc, 0, false, SweepDirection.CounterClockwise);
            path.EndFigure(isClosed: false);
        }

        context.DrawGeometry(Fill, Stroke is { } stroke ? new Pen(stroke) : null, outline);
    }
}
