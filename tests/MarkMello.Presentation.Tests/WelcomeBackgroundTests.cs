using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using MarkMello.Presentation.Views;

namespace MarkMello.Presentation.Tests;

[Collection(AvaloniaHeadlessTestGroup.Name)]
public sealed class WelcomeBackgroundTests(AvaloniaHeadlessFixture fixture)
{
    [Theory]
    [InlineData(11, 30, "Autumn")]
    [InlineData(12, 1, "Winter")]
    [InlineData(2, 28, "Winter")]
    [InlineData(3, 1, "Winter")]
    [InlineData(6, 1, "Winter")]
    [InlineData(8, 31, "Winter")]
    [InlineData(9, 1, "Autumn")]
    public Task CalendarSeasonsUseTheMostRecentAvailableWallpaper(int month, int day, string wallpaperSeason)
    {
        return fixture.RunAsync(() =>
        {
            var view = new WelcomeView();
            var date = new DateTimeOffset(2026, month, day, 0, 0, 0, TimeSpan.Zero);

            Assert.Same(GetExpectedBrush(view, wallpaperSeason, ThemeVariant.Light),
                SeasonalWelcomeBackground.Resolve(view.Resources, date, ThemeVariant.Light));
            Assert.Same(GetExpectedBrush(view, wallpaperSeason, ThemeVariant.Dark),
                SeasonalWelcomeBackground.Resolve(view.Resources, date, ThemeVariant.Dark));

            return Task.CompletedTask;
        });
    }

    [Fact]
    public Task BackgroundFollowsThemeChangesWithoutRecreatingTheWelcomeView()
    {
        return fixture.RunAsync(() =>
        {
            var time = new TestTimeProvider { UtcNow = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero) };
            var view = new WelcomeView(time);
            var window = new Window
            {
                Content = view,
                RequestedThemeVariant = ThemeVariant.Light
            };
            window.Show();
            try
            {
                var surface = view.FindControl<Grid>("WelcomeBackgroundSurface")!;
                var light = Assert.IsType<ImageBrush>(surface.Background);
                Assert.Same(GetExpectedBrush(view, "Winter", ThemeVariant.Light), light);
                Assert.IsType<Bitmap>(light.Source);
                Assert.Equal(Stretch.UniformToFill, light.Stretch);

                window.RequestedThemeVariant = ThemeVariant.Dark;
                var dark = Assert.IsType<ImageBrush>(surface.Background);
                Assert.Same(GetExpectedBrush(view, "Winter", ThemeVariant.Dark), dark);
                Assert.IsType<Bitmap>(dark.Source);
                Assert.NotSame(light.Source, dark.Source);
                Assert.Equal(Stretch.UniformToFill, dark.Stretch);

                window.RequestedThemeVariant = ThemeVariant.Light;
                Assert.Same(light, surface.Background);
            }
            finally
            {
                window.Close();
            }

            return Task.CompletedTask;
        });
    }

    [Fact]
    public Task ReturningToWelcomeUsesTheCurrentSeasonInTheLocalTimeZone()
    {
        return fixture.RunAsync(() =>
        {
            var time = new TestTimeProvider { UtcNow = new DateTimeOffset(2026, 11, 30, 20, 59, 0, TimeSpan.Zero) };
            var view = new WelcomeView(time);
            var window = new Window { Content = view, RequestedThemeVariant = ThemeVariant.Light };
            window.Show();
            try
            {
                var surface = view.FindControl<Grid>("WelcomeBackgroundSurface")!;
                Assert.Same(GetExpectedBrush(view, "Autumn", ThemeVariant.Light), surface.Background);

                view.IsVisible = false;
                time.UtcNow = time.UtcNow.AddMinutes(1);
                view.IsVisible = true;

                Assert.Same(GetExpectedBrush(view, "Winter", ThemeVariant.Light), surface.Background);
            }
            finally
            {
                window.Close();
            }

            return Task.CompletedTask;
        });
    }

    private static ImageBrush GetExpectedBrush(WelcomeView view, string season, ThemeVariant theme)
    {
        Assert.True(view.Resources.TryGetResource($"MmWelcome{season}BackgroundBrush", theme, out var resource));
        return Assert.IsType<ImageBrush>(resource);
    }

    private sealed class TestTimeProvider : TimeProvider
    {
        public DateTimeOffset UtcNow { get; set; }

        public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.CreateCustomTimeZone(
            "Test UTC+3", TimeSpan.FromHours(3), "UTC+3", "UTC+3");

        public override DateTimeOffset GetUtcNow() => UtcNow;
    }
}
