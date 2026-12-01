using MarkMello.Domain;

namespace MarkMello.Presentation.Tests;

internal sealed partial class InMemorySettingsStore
{
    private ViewerPreferences _viewerPreferences = ViewerPreferences.Default;

    public event EventHandler<ViewerPreferences>? ViewerPreferencesChanged;

    public ValueTask<ViewerPreferences> LoadViewerPreferencesAsync(CancellationToken cancellationToken = default)
        => ValueTask.FromResult(_viewerPreferences);

    public ValueTask SaveViewerPreferencesAsync(ViewerPreferences preferences, CancellationToken cancellationToken = default)
    {
        _viewerPreferences = preferences;
        ViewerPreferencesChanged?.Invoke(this, preferences);
        return ValueTask.CompletedTask;
    }
}
