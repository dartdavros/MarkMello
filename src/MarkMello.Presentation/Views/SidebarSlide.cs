using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Styling;

namespace MarkMello.Presentation.Views;

/// <summary>Animates a clipped sidebar without changing how its splitter resizes the column.</summary>
internal sealed class SidebarSlide : Animatable
{
    private static readonly StyledProperty<double> RevealWidthProperty =
        AvaloniaProperty.Register<SidebarSlide, double>("RevealWidth");

    private readonly ColumnDefinition _column;
    private readonly Border _viewport;
    private readonly ContentControl _host;
    private readonly GridSplitter _splitter;
    private readonly Action<bool>? _contentVisibilityChanged;
    private object? _targetContent;
    private double _targetWidth;
    private CancellationTokenSource? _animation;

    public SidebarSlide(
        ColumnDefinition column,
        Border viewport,
        ContentControl host,
        GridSplitter splitter,
        Action<bool>? contentVisibilityChanged = null)
    {
        _column = column;
        _viewport = viewport;
        _host = host;
        _splitter = splitter;
        _contentVisibilityChanged = contentVisibilityChanged;
    }

    public void Update(object? content, double preferredWidth, double minimumWidth, bool animate)
    {
        var visible = content is not null;
        var targetWidth = visible ? preferredWidth : 0;
        if (animate && _animation is not null && ReferenceEquals(content, _targetContent) && targetWidth == _targetWidth)
        {
            return;
        }

        var toggled = visible != (_targetContent is not null);
        var currentWidth = _column.Width.IsAbsolute ? _column.Width.Value : _column.ActualWidth;
        Stop();
        _targetContent = content;
        _targetWidth = targetWidth;

        if (animate && toggled && currentWidth != targetWidth)
        {
            _column.MinWidth = 0;
            _viewport.IsHitTestVisible = false;
            _splitter.IsVisible = false;
            _host.HorizontalAlignment = HorizontalAlignment.Left;
            _host.Width = preferredWidth;
            if (visible)
            {
                ApplyContent(content);
            }

            var animation = new CancellationTokenSource();
            _animation = animation;
            _ = AnimateAsync(currentWidth, targetWidth, minimumWidth, animation);
            return;
        }

        ApplyLayout(minimumWidth);
    }

    public void Stop()
    {
        var animation = _animation;
        _animation = null;
        animation?.Cancel();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == RevealWidthProperty && _animation is not null)
        {
            _column.Width = new GridLength(GetValue(RevealWidthProperty));
        }
    }

    private async Task AnimateAsync(double from, double to, double minimumWidth, CancellationTokenSource animation)
    {
        var slide = new Animation
        {
            Duration = TimeSpan.FromMilliseconds(150),
            Easing = new CubicEaseInOut(),
            Children =
            {
                new KeyFrame { Cue = new Cue(0), Setters = { new Setter(RevealWidthProperty, from) } },
                new KeyFrame { Cue = new Cue(1), Setters = { new Setter(RevealWidthProperty, to) } }
            }
        };

        try
        {
            await slide.RunAsync(this, animation.Token);
            if (ReferenceEquals(_animation, animation))
            {
                _animation = null;
                ApplyLayout(minimumWidth);
            }
        }
        catch (OperationCanceledException) when (animation.IsCancellationRequested)
        {
        }
        finally
        {
            animation.Dispose();
        }
    }

    private void ApplyLayout(double minimumWidth)
    {
        var visible = _targetContent is not null;
        _column.MinWidth = visible ? minimumWidth : 0;
        _column.Width = new GridLength(_targetWidth);
        ApplyContent(_targetContent);
        _host.Width = double.NaN;
        _host.HorizontalAlignment = HorizontalAlignment.Stretch;
        _viewport.IsHitTestVisible = visible;
        _splitter.IsVisible = visible;
    }

    private void ApplyContent(object? content)
    {
        var visibilityChanged = (content is not null) != (_host.Content is not null);
        _host.Content = content;
        if (visibilityChanged)
        {
            _contentVisibilityChanged?.Invoke(content is not null);
        }
    }
}
