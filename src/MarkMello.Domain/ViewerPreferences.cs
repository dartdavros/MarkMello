namespace MarkMello.Domain;

public sealed record ViewerPreferences(bool IsReadOnly = true, bool ShowStatusBars = true)
{
    public static ViewerPreferences Default { get; } = new();
}
