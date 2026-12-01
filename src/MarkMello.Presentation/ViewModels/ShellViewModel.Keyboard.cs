using CommunityToolkit.Mvvm.Input;

namespace MarkMello.Presentation.ViewModels;

public partial class ShellViewModel
{
    [RelayCommand]
    private async Task ClearErrorAsync()
    {
        if (IsFindBarOpen)
        {
            IsFindBarOpen = false;
            return;
        }

        if (IsDirtyPromptOpen)
        {
            CancelDirtyPrompt();
            return;
        }

        if (HasOpenOverlay)
        {
            CloseOverlayCore();
            return;
        }

        if (IsEditMode && ToggleEditModeCommand.CanExecute(null))
        {
            await ToggleEditModeCommand.ExecuteAsync(null).ConfigureAwait(true);
            return;
        }

        if (State == ViewState.LoadError)
        {
            State = Document is null ? ViewState.NoDocument : ViewState.Viewing;
            ClearLoadError();
            RefreshWindowTitle();
        }
    }
}
