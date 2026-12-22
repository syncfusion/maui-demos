using SampleBrowser.Maui.Base;
using Syncfusion.Maui.Spreadsheet;

namespace SampleBrowser.Maui.Spreadsheet.SfSpreadsheet;

/// <summary>Loads one workbook into the spreadsheet that is the page's only content.</summary>
internal static class SpreadsheetSampleLoader
{
    internal static void Attach(SampleView page, Func<string> workbookJson)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(workbookJson);

        var spreadsheet =
            (Syncfusion.Maui.Spreadsheet.SfSpreadsheet)((Grid)page.Content).Children[0];

        // Start before the page enters the visual tree. This lets ReplaceWorkbookAsync
        // register the initial workbook before SfSpreadsheet's Loaded event starts the
        // HybridWebView/EJ2 host. Waiting for page.Loaded races with the control's own
        // Loaded handler and can cause EJ2 to render an empty workbook first.
        _ = LoadWorkbookAsync();

        async Task LoadWorkbookAsync()
        {
            SpreadsheetOperationResult load;
            try
            {
                // Workbook builders in the samples create plain CLR objects and JSON.
                // Running here, before the first await, guarantees that the initial JSON
                // is available before the page can be attached and loaded.
                string json = workbookJson();
                load = await spreadsheet.ReplaceWorkbookAsync(json).ConfigureAwait(false);
            }
            catch (Exception exception)
            {
                await ShowErrorWhenLoadedAsync(
                    page,
                    "The workbook could not be loaded.",
                    exception.Message).ConfigureAwait(false);
                return;
            }

            if (!load.Succeeded)
            {
                await ShowErrorWhenLoadedAsync(
                    page,
                    "The workbook could not be loaded.",
                    load.Message).ConfigureAwait(false);
            }
        }
    }

    private static async Task ShowErrorWhenLoadedAsync(
        SampleView page,
        string title,
        string? detail)
    {
        if (page.Window?.Page is Page)
        {
            await ShowErrorAsync(page, title, detail).ConfigureAwait(false);
            return;
        }

        var completion = new TaskCompletionSource(
            TaskCreationOptions.RunContinuationsAsynchronously);

        void OnLoaded(object? sender, EventArgs args)
        {
            page.Loaded -= OnLoaded;
            completion.TrySetResult();
        }

        page.Loaded += OnLoaded;
        await completion.Task.ConfigureAwait(false);
        await ShowErrorAsync(page, title, detail).ConfigureAwait(false);
    }

    private static async Task ShowErrorAsync(
        SampleView page,
        string title,
        string? detail)
    {
        if (page.Window?.Page is Page host)
        {
            await host.DisplayAlertAsync(
                title,
                detail ?? "Unknown error.",
                "OK");
        }
    }
}
