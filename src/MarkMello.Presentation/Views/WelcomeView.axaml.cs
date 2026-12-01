using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace MarkMello.Presentation.Views;

public partial class WelcomeView : UserControl
{
    private static readonly Uri SupportUri = new("https://markmello.ru/donate");
    private readonly TimeProvider _timeProvider;
    private readonly DispatcherTimer _backgroundRefreshTimer;

    public WelcomeView()
        : this(TimeProvider.System)
    {
    }

    internal WelcomeView(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        _backgroundRefreshTimer = new DispatcherTimer(DispatcherPriority.Background)
        {
            Interval = TimeSpan.FromMinutes(1)
        };
        InitializeComponent();

        _backgroundRefreshTimer.Tick += (_, _) => RefreshBackground();
        ActualThemeVariantChanged += (_, _) =>
        {
            if (_backgroundRefreshTimer.IsEnabled)
            {
                RefreshBackground();
            }
        };
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateBackgroundRefresh();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _backgroundRefreshTimer.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsVisibleProperty && this.IsAttachedToVisualTree())
        {
            UpdateBackgroundRefresh();
        }
    }

    private void UpdateBackgroundRefresh()
    {
        if (!IsVisible)
        {
            _backgroundRefreshTimer.Stop();
            return;
        }

        RefreshBackground();
        _backgroundRefreshTimer.Start();
    }

    private void RefreshBackground()
        => WelcomeBackgroundSurface.Background = SeasonalWelcomeBackground.Resolve(
            Resources, _timeProvider.GetLocalNow(), ActualThemeVariant);

    private async void OnSupportClick(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this)?.Launcher is { } launcher)
        {
            await launcher.LaunchUriAsync(SupportUri).ConfigureAwait(true);
        }
    }
}
