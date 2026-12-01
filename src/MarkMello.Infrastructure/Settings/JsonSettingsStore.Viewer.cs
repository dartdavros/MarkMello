using MarkMello.Domain;

namespace MarkMello.Infrastructure.Settings;

public sealed partial class JsonSettingsStore
{
    private ViewerPreferences _viewerPreferences = ViewerPreferences.Default;

    public event EventHandler<ViewerPreferences>? ViewerPreferencesChanged;

    public ValueTask<ViewerPreferences> LoadViewerPreferencesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_gate)
        {
            EnsureLoadedCore();
            return ValueTask.FromResult(_viewerPreferences);
        }
    }

    public ValueTask SaveViewerPreferencesAsync(ViewerPreferences preferences, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(preferences);

        lock (_gate)
        {
            EnsureLoadedCore();
            if (_viewerPreferences == preferences)
            {
                return ValueTask.CompletedTask;
            }

            _viewerPreferences = preferences;
            PersistCore();
        }

        ViewerPreferencesChanged?.Invoke(this, preferences);
        return ValueTask.CompletedTask;
    }
}
