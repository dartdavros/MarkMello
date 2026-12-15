using Avalonia;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Themes.Fluent;
using Avalonia.VisualTree;
using MarkMello.Domain;
using MarkMello.Presentation.Views;
using MarkMello.Presentation.Views.Markdown;

namespace MarkMello.Presentation.Tests;

[Collection(AvaloniaHeadlessTestGroup.Name)]
public sealed class WideTableLayoutTests(AvaloniaHeadlessFixture fixture)
{
    [Fact]
    public Task SettingsToggleWidensOnlyTablesAndScrollsWhenColumnsDoNotFit()
    {
        return fixture.RunAsync(async () =>
        {
            var shell = ShellViewModelTests.CreateAdvancedReadingTestShell();
            shell.RenderedDocument = new RenderedMarkdownDocument(
            [
                new MarkdownParagraphBlock([new MarkdownTextInline("The reading column")]),
                CreateTable(6),
                CreateTable(18)
            ]);

            var settings = new ReadingLayoutSettingsView();
            var viewer = new ViewerView();
            var content = new DockPanel { Children = { settings, viewer } };
            DockPanel.SetDock(settings, Dock.Top);
            var window = new Window
            {
                Width = 1520,
                Height = 820,
                DataContext = shell,
                Content = content
            };
            window.Styles.Add(new FluentTheme());
            window.Show();

            try
            {
                var checkBox = Assert.Single(settings.GetLogicalDescendants().OfType<CheckBox>());
                var view = viewer.FindControl<MarkdownDocumentView>("DocumentView")!;
                var before = GetBlocks(view);
                Assert.False(checkBox.IsChecked);
                Assert.Equal(ReadingPreferences.MediumContentWidth, before[0].Bounds.Width);
                Assert.Equal(before[0].Bounds.Width, before[1].Bounds.Width);
                var paragraphOrigin = before[0].TranslatePoint(default, viewer);

                await ToggleAndRenderAsync(view, checkBox, true);
                window.UpdateLayout();

                var after = GetBlocks(view);
                Assert.True(shell.DocumentReadingPreferences.WideTables);
                Assert.Equal(before[0].Bounds.Width, after[0].Bounds.Width);
                Assert.Equal(paragraphOrigin, after[0].TranslatePoint(default, viewer));
                Assert.True(after[1].Bounds.Width > after[0].Bounds.Width);
                Assert.Equal(after[1].Bounds.Width, after[2].Bounds.Width);
                Assert.Equal(0, GetTableScroll(after[1]).ScrollBarMaximum.X);
                var overflow = GetTableScroll(after[2]);
                Assert.True(overflow.ScrollBarMaximum.X > 0);
                overflow.Offset = new Vector(overflow.ScrollBarMaximum.X, 0);
                Assert.Equal(overflow.ScrollBarMaximum.X, overflow.Offset.X);

                await ToggleAndRenderAsync(view, checkBox, false);
                window.UpdateLayout();

                Assert.False(shell.DocumentReadingPreferences.WideTables);
                Assert.Equal(before[1].Bounds.Width, GetBlocks(view)[1].Bounds.Width);
                Assert.Empty(view.GetLogicalDescendants().OfType<MarkdownTableScrollViewer>());
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static async Task ToggleAndRenderAsync(MarkdownDocumentView view, CheckBox checkBox, bool value)
    {
        var rendered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnRendered(object? sender, EventArgs e) => rendered.TrySetResult();

        view.DocumentRendered += OnRendered;
        try
        {
            checkBox.IsChecked = value;
            await rendered.Task.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
        }
        finally
        {
            view.DocumentRendered -= OnRendered;
        }
    }

    private static MarkdownTableBlock CreateTable(int columns)
        => new(
            Enumerable.Range(1, columns).Select(index => new MarkdownTableCell(
                [new MarkdownTextInline($"Column {index}")])).ToArray(),
            []);

    private static Control[] GetBlocks(MarkdownDocumentView view)
        => Assert.IsAssignableFrom<StackPanel>(Assert.IsType<Border>(view.Content).Child).Children.ToArray();

    private static MarkdownTableScrollViewer GetTableScroll(Control table)
        => Assert.IsType<MarkdownTableScrollViewer>(Assert.IsType<Border>(table).Child);
}
