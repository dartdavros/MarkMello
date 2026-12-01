using Avalonia;

namespace MarkMello.Presentation.Views;

public sealed partial class MarkdownDocumentView
{
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<MarkdownDocumentView, bool>(nameof(IsReadOnly), defaultValue: true);

    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    private void StopInlineEditingIfReadOnly()
    {
        if (!IsReadOnly)
        {
            return;
        }

        CancelPendingQuickEditTimer();
        CommitQuickEditor();
    }
}
