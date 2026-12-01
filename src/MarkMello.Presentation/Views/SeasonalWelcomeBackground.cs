using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace MarkMello.Presentation.Views;

internal static class SeasonalWelcomeBackground
{
    private enum Season
    {
        Winter,
        Spring,
        Summer,
        Autumn
    }

    internal static IBrush? Resolve(IResourceDictionary resources, DateTimeOffset localDate, ThemeVariant theme)
    {
        var season = localDate.Month switch
        {
            12 or <= 2 => Season.Winter,
            <= 5 => Season.Spring,
            <= 8 => Season.Summer,
            _ => Season.Autumn
        };
        var wallpaperTheme = theme == ThemeVariant.Dark ? ThemeVariant.Dark : ThemeVariant.Light;

        for (var remaining = 4; remaining > 0; remaining--)
        {
            if (resources.TryGetResource($"MmWelcome{season}BackgroundBrush", wallpaperTheme, out var resource)
                && resource is IBrush brush)
            {
                return brush;
            }

            season = season == Season.Winter ? Season.Autumn : season - 1;
        }

        return null;
    }
}
