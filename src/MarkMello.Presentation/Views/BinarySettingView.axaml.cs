using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace MarkMello.Presentation.Views;

public partial class BinarySettingView : UserControl
{
    public static readonly StyledProperty<string?> LabelProperty =
        AvaloniaProperty.Register<BinarySettingView, string?>(nameof(Label));

    public static readonly StyledProperty<string?> OnLabelProperty =
        AvaloniaProperty.Register<BinarySettingView, string?>(nameof(OnLabel));

    public static readonly StyledProperty<string?> OffLabelProperty =
        AvaloniaProperty.Register<BinarySettingView, string?>(nameof(OffLabel));

    public static readonly StyledProperty<bool> ValueProperty =
        AvaloniaProperty.Register<BinarySettingView, bool>(nameof(Value));

    public BinarySettingView() => InitializeComponent();

    public string? Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string? OnLabel
    {
        get => GetValue(OnLabelProperty);
        set => SetValue(OnLabelProperty, value);
    }

    public string? OffLabel
    {
        get => GetValue(OffLabelProperty);
        set => SetValue(OffLabelProperty, value);
    }

    public bool Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    private void OnEnableClick(object? sender, RoutedEventArgs e) => SetCurrentValue(ValueProperty, true);

    private void OnDisableClick(object? sender, RoutedEventArgs e) => SetCurrentValue(ValueProperty, false);
}
