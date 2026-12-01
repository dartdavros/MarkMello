using Avalonia.Headless;
using Avalonia.Input;
using MarkMello.Domain;
using MarkMello.Infrastructure.Settings;

namespace MarkMello.Presentation.Tests;

public sealed partial class QuickInlineEditingScenarioTests
{
    [Fact]
    public Task ReadOnlyByDefaultPreventsClickEditingAndKeepsTextSelection()
        => _fixture.RunAsync(async () =>
        {
            var scenario = await Scenario.CreateAsync(enableInlineEditing: false);
            var point = scenario.GetPointInsideFirstParagraph();
            Assert.True(scenario.ViewModel.IsReadOnly);
            Assert.True(scenario.DocumentView.IsReadOnly);

            scenario.Window.MouseDown(point, MouseButton.Left);
            scenario.Window.MouseUp(point, MouseButton.Left);
            await Task.Delay(400);
            await Scenario.SettleAsync();

            Assert.Null(scenario.FindActiveEditor());
            scenario.DocumentView.SelectAll();
            Assert.Contains("First paragraph", scenario.DocumentView.SelectedText);
        });

    [Fact]
    public Task EscapeLeavesFullEditorAndPromptsBeforeDiscardingChanges()
        => _fixture.RunAsync(async () =>
        {
            var scenario = await Scenario.CreateAsync(enableInlineEditing: false);
            var viewModel = scenario.ViewModel;
            scenario.DocumentView.Focus();

            await viewModel.ToggleEditModeCommand.ExecuteAsync(null);
            scenario.Window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            await Scenario.SettleAsync();
            Assert.False(viewModel.IsEditMode);

            await viewModel.ToggleEditModeCommand.ExecuteAsync(null);
            viewModel.EditorSession!.SourceText = TypedText + FirstContent;
            scenario.Window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            await Scenario.SettleAsync();

            Assert.True(viewModel.IsEditMode);
            Assert.True(viewModel.IsDirtyPromptOpen);
            Assert.Equal(TypedText + FirstContent, viewModel.EditorSession.SourceText);

            scenario.Window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            await Scenario.SettleAsync();
            Assert.True(viewModel.IsEditMode);
            Assert.False(viewModel.IsDirtyPromptOpen);
        });

    [Fact]
    public async Task ViewerPreferencesUseDefaultsForOlderSettingsAndRoundTrip()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await File.WriteAllTextAsync(Path.Combine(directory.FullName, "settings.json"), """{"theme":"Dark"}""");
            var store = new JsonSettingsStore(directory.FullName);

            Assert.Equal(new ViewerPreferences(IsReadOnly: true, ShowStatusBars: true),
                await store.LoadViewerPreferencesAsync());

            var changed = new ViewerPreferences(IsReadOnly: false, ShowStatusBars: false);
            await store.SaveViewerPreferencesAsync(changed);
            var reopened = new JsonSettingsStore(directory.FullName);

            Assert.Equal(changed, await reopened.LoadViewerPreferencesAsync());
            Assert.Equal(ThemeMode.Dark, await reopened.LoadThemeAsync());
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
