using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Input;
using MarkMello.Presentation.Controls;
using MarkMello.Presentation.ViewModels;

namespace MarkMello.Presentation.Views;

/// <summary>
/// Полоса вкладок. Активация и средний клик обрабатываются здесь, потому что
/// это жесты, а не команды: XAML-кнопка на всю вкладку сломала бы крестик внутри неё.
/// </summary>
public partial class TabStripView : UserControl
{
    public const double StripHeight = 34;
    public static Thickness TabInsets { get; } = new(ActiveTabChrome.LowerRadius, 0);
    public static Thickness TabCurveOutset { get; } = new(-ActiveTabChrome.LowerRadius, 0);
    public static CornerRadius TabTopCorners { get; } = new(ActiveTabChrome.LowerRadius, ActiveTabChrome.LowerRadius, 0, 0);
    public static FuncValueConverter<bool, int> ActiveTabZIndexConverter { get; } = new(isActive => isActive ? 1 : 0);

    public TabStripView()
    {
        InitializeComponent();
    }

    private void OnStripSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (DataContext is ShellViewModel viewModel)
        {
            // Ширина полосы — единственное, что решает, сколько вкладок помещается.
            viewModel.OpenDocuments.AvailableWidth = Math.Max(1, e.NewSize.Width - TabInsets.Left - TabInsets.Right);
        }
    }

    private void OnTabPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control { DataContext: DocumentTabViewModel tab }
            || DataContext is not ShellViewModel viewModel)
        {
            return;
        }

        var point = e.GetCurrentPoint(this);

        if (point.Properties.IsMiddleButtonPressed)
        {
            viewModel.OpenDocuments.CloseCommand.Execute(tab);
            e.Handled = true;
            return;
        }

        if (point.Properties.IsLeftButtonPressed)
        {
            viewModel.OpenDocuments.ActivateCommand.Execute(tab);
        }
    }
}
