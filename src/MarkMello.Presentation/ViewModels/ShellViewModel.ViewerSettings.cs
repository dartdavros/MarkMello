using MarkMello.Domain;

namespace MarkMello.Presentation.ViewModels;

public partial class ShellViewModel
{
    private ViewerPreferences _viewerPreferences = ViewerPreferences.Default;
    private bool _observesViewerPreferences;

    public bool IsReadOnly
    {
        get => _viewerPreferences.IsReadOnly;
        set => SaveViewerPreferences(_viewerPreferences with { IsReadOnly = value });
    }

    public bool ShowStatusBars
    {
        get => _viewerPreferences.ShowStatusBars;
        set => SaveViewerPreferences(_viewerPreferences with { ShowStatusBars = value });
    }

    public string ReadOnlyLabel => _localization["ReadOnlyLabel"];
    public string StatusBarsLabel => _localization["StatusBarsLabel"];

    private async Task InitializeViewerPreferencesAsync()
    {
        ApplyViewerPreferences(await _settings.LoadViewerPreferencesAsync().ConfigureAwait(true));
        if (!_observesViewerPreferences)
        {
            _settings.ViewerPreferencesChanged += OnViewerPreferencesChanged;
            _observesViewerPreferences = true;
        }
    }

    internal void StopObservingViewerPreferences()
    {
        _settings.ViewerPreferencesChanged -= OnViewerPreferencesChanged;
        _observesViewerPreferences = false;
    }

    private void SaveViewerPreferences(ViewerPreferences preferences)
    {
        if (_viewerPreferences == preferences)
        {
            return;
        }

        ApplyViewerPreferences(preferences);
        _ = _settings.SaveViewerPreferencesAsync(preferences).AsTask();
    }

    private void OnViewerPreferencesChanged(object? sender, ViewerPreferences preferences)
        => ApplyViewerPreferences(preferences);

    private void ApplyViewerPreferences(ViewerPreferences preferences)
    {
        var previous = _viewerPreferences;
        _viewerPreferences = preferences;

        if (previous.IsReadOnly != preferences.IsReadOnly)
        {
            OnPropertyChanged(nameof(IsReadOnly));
        }

        if (previous.ShowStatusBars != preferences.ShowStatusBars)
        {
            OnPropertyChanged(nameof(ShowStatusBars));
        }
    }
}
