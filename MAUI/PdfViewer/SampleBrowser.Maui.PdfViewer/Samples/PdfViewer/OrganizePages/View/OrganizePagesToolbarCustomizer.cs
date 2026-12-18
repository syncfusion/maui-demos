using Syncfusion.Maui.PdfViewer;
using PdfViewerControl = Syncfusion.Maui.PdfViewer.SfPdfViewer;
using PdfToolbarItem = Syncfusion.Maui.PdfViewer.ToolbarItem;

namespace SampleBrowser.Maui.PdfViewer.SfPdfViewer;

/// <summary>
/// Adds Extract Pages, Import Document and Save As actions to the built-in Page Organizer
/// toolbars. Only public APIs are used: <see cref="PdfViewerControl.Toolbars"/> to extend the
/// toolbars, and the PageOrganizer methods to import, extract and save pages.
/// </summary>
internal sealed class OrganizePagesToolbarCustomizer
{
    // Icon glyphs from the MauiMaterialAssets font.
    const string ExtractPagesGlyph = "\uE7FB";
    const string ImportDocumentGlyph = "\uE7EA";
    const string SaveAsGlyph = "\uE77E";
    const string IconFontFamily = "MauiMaterialAssets";

    // Names of the built-in Page Organizer toolbars.
    const string DesktopCommandToolbarName = "PageOrganizerCommandToolbar";
    const string DesktopFooterToolbarName = "PageOrganizerFooterToolbar";
    const string MobileCommandToolbarName = "PageOrganizerMobileCommandToolbar";
    const string MobileOperationsToolbarName = "PageOrganizerMobileOperationsToolbar";

    static readonly Color PrimaryColor = Color.FromArgb("#6750A4");

    readonly PdfViewerControl pdfViewer;
    bool isBusy;

#if WINDOWS || MACCATALYST
    Button? desktopExtractButton;
    View? desktopImportAction;
#endif

    internal OrganizePagesToolbarCustomizer(PdfViewerControl pdfViewer)
    {
        this.pdfViewer = pdfViewer;
    }

    /// <summary>
    /// Adds the toolbar items and subscribes to the Save As event.
    /// </summary>
    internal void Attach()
    {
        pdfViewer.PageOrganizer.SaveAsRequested += OnSaveAsRequested;
#if WINDOWS || MACCATALYST
        pdfViewer.PropertyChanged += OnPdfViewerPropertyChanged;
        AddDesktopToolbarItems();
#else
        AddMobileToolbarItems();
#endif
    }

    internal void Detach()
    {
        pdfViewer.PageOrganizer.SaveAsRequested -= OnSaveAsRequested;
#if WINDOWS || MACCATALYST
        pdfViewer.PropertyChanged -= OnPdfViewerPropertyChanged;
        if (desktopImportAction?.Parent is Layout importParent)
            importParent.Remove(desktopImportAction);
#endif
    }

#if WINDOWS || MACCATALYST
    /// <summary>
    /// Desktop: Extract Pages and Import Document are added to the command toolbar, and Save As
    /// is added to the bottom toolbar immediately left of Save.
    /// </summary>
    void AddDesktopToolbarItems()
    {
        Syncfusion.Maui.PdfViewer.Toolbar? commandToolbar = pdfViewer.Toolbars?.GetByName(DesktopCommandToolbarName);
        Syncfusion.Maui.PdfViewer.Toolbar? footerToolbar = pdfViewer.Toolbars?.GetByName(DesktopFooterToolbarName);

        if (commandToolbar?.Items != null)
        {
            desktopExtractButton = CreateIconButton(ExtractPagesGlyph, "PageOrganizerSampleExtractPages", OnExtractPagesClicked);
            commandToolbar.Items.Insert(commandToolbar.Items.Count, new PdfToolbarItem(desktopExtractButton, "Extract Pages"));

            // Import Document is not a toolbar item on desktop: toolbar items are start aligned
            // and share a third of the bar, which truncates the text. It is placed in the
            // command bar itself, at the right corner (see TryPlaceDesktopImportAction).
            desktopImportAction = CreateImportDocumentAction(40, 14, new Thickness(8, 0));
            desktopImportAction.HorizontalOptions = LayoutOptions.End;
            desktopImportAction.VerticalOptions = LayoutOptions.Center;
            desktopImportAction.Margin = new Thickness(0, 0, 16, 0);
            desktopImportAction.ZIndex = 10;
        }

        if (footerToolbar?.Items != null)
        {
            // The footer content grid has the page count in the first (star) column and Save in
            // the second (auto) column. Aligning Save As to the end of the first column places it
            // directly left of Save.
            Button saveAsButton = new()
            {
                Text = "Save As",
                FontSize = 14,
                FontAttributes = FontAttributes.None,
                TextColor = PrimaryColor,
                BackgroundColor = Colors.Transparent,
                BorderColor = Colors.Transparent,
                Padding = new Thickness(8, 10),
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.Center,
                AutomationId = "PageOrganizerSampleSaveAs"
            };
            saveAsButton.Clicked += OnSaveAsClicked;
            footerToolbar.Items.Add(new PdfToolbarItem(saveAsButton, "Save As"));
        }
    }

    void OnPdfViewerPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PdfViewerControl.IsPageOrganizerVisible) && pdfViewer.IsPageOrganizerVisible)
            TryPlaceDesktopImportAction(attempt: 0);
    }

    /// <summary>
    /// Adds Import Document to the Page Organizer command bar, at its right corner. The command
    /// bar is the grid that holds the toolbar's three-column content grid, so it is found from
    /// the Extract Pages button once the toolbar has been rendered.
    /// </summary>
    void TryPlaceDesktopImportAction(int attempt)
    {
        if (desktopImportAction == null || desktopExtractButton == null || desktopImportAction.Parent != null)
            return;

        Element? element = desktopExtractButton.Parent;
        while (element != null && !(element is Grid grid && grid.ColumnDefinitions.Count == 3))
            element = element.Parent;

        if (element?.Parent is Grid commandBar)
        {
            commandBar.Children.Add(desktopImportAction);
            return;
        }

        // The toolbar may not be rendered yet; try again shortly.
        if (attempt < 10)
            pdfViewer.Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(200), () => TryPlaceDesktopImportAction(attempt + 1));
    }
#else
    /// <summary>
    /// Mobile: Extract Pages is placed right of Redo and Import Document (icon and text) is
    /// placed left of More Options in the command toolbar. Save As goes to the bottom operations
    /// toolbar, because the More Options menu belongs to the control.
    /// </summary>
    void AddMobileToolbarItems()
    {
        Syncfusion.Maui.PdfViewer.Toolbar? commandToolbar = pdfViewer.Toolbars?.GetByName(MobileCommandToolbarName);
        Syncfusion.Maui.PdfViewer.Toolbar? operationsToolbar = pdfViewer.Toolbars?.GetByName(MobileOperationsToolbarName);

        if (commandToolbar?.Items != null)
        {
            Button extractButton = CreateIconButton(ExtractPagesGlyph, "PageOrganizerSampleExtractPages", OnExtractPagesClicked);
            extractButton.HorizontalOptions = LayoutOptions.Start;
            View importAction = CreateImportDocumentAction(44, 12, new Thickness(4, 0));
            importAction.HorizontalOptions = LayoutOptions.End;

            int moreOptionsIndex = commandToolbar.Items.GetByName("MoreOptions")?.Index ?? commandToolbar.Items.Count;
            commandToolbar.Items.Insert(moreOptionsIndex, new PdfToolbarItem(extractButton, "Extract Pages"));
            commandToolbar.Items.Insert(moreOptionsIndex + 1, new PdfToolbarItem(importAction, "ImportDocument"));
            FitMobileCommandToolbarColumns(importAction, extractButton);
        }

        if (operationsToolbar?.Items != null)
        {
            operationsToolbar.Items.Add(new PdfToolbarItem(
                CreateIconButton(SaveAsGlyph, "PageOrganizerSampleSaveAs", OnSaveAsClicked),
                "Save As"));
        }
    }

    /// <summary>
    /// Custom items get equally sized (star) columns. Size the Extract column to its content
    /// and let the Import Document column take the remaining space so that it ends right next
    /// to More Options.
    /// </summary>
    static void FitMobileCommandToolbarColumns(View importAction, View extractButton)
    {
        if (importAction.Parent is not Grid grid)
            return;

        foreach (View child in grid.Children.OfType<View>())
        {
            int column = Grid.GetColumn(child);
            if (column < 0 || column >= grid.ColumnDefinitions.Count)
                continue;

            if (ReferenceEquals(child, importAction))
                grid.ColumnDefinitions[column].Width = GridLength.Star;
            else if (ReferenceEquals(child, extractButton) || child.AutomationId == "PageOrganizerMobileOverflow")
                grid.ColumnDefinitions[column].Width = GridLength.Auto;
        }
    }
#endif

    /// <summary>
    /// Extracts the pages that are selected in the Page Organizer and saves them as one PDF file.
    /// </summary>
    async void OnExtractPagesClicked(object? sender, EventArgs e)
    {
        if (isBusy)
            return;

        int[] selectedPages = pdfViewer.PageOrganizer.GetSelectedPageIndexes();
        if (selectedPages.Length == 0)
        {
            await ShowAlertAsync("Extract Pages", "Select at least one page to extract.");
            return;
        }

        try
        {
            isBusy = true;
            using Stream extractedStream = await pdfViewer.PageOrganizer.ExtractPagesAsStreamAsync(selectedPages);
            string? filePath = await FileService.SaveAsAsync("Extracted_Pages.pdf", extractedStream);
            await ShowAlertAsync("Extract Pages", $"The selected pages are extracted and saved to {filePath}.");
        }
        catch (Exception exception)
        {
            await ShowAlertAsync("Extract Pages", $"Unable to extract the pages. {exception.Message}");
        }
        finally
        {
            isBusy = false;
        }
    }

    /// <summary>
    /// Lets the user pick a PDF file and inserts its pages at the start of the document with
    /// InsertPagesAsync. The Page Organizer refreshes itself after the insertion.
    /// </summary>
    async void OnImportDocumentTapped(object? sender, EventArgs e)
    {
        if (isBusy)
            return;

        PdfFileData? fileData = null;
        try
        {
            isBusy = true;
            fileData = await FileService.OpenFile("pdf");
            if(fileData?.Stream == null)
                throw new InvalidOperationException("The file stream is null.");
            await pdfViewer.PageOrganizer.InsertPagesAsync(0, fileData.Stream);
            await ShowAlertAsync("Import Document", $"{fileData.FileName} is imported successfully.");
        }
        catch (Exception exception)
        {
            await ShowAlertAsync("Import Document", $"Unable to import the document. {exception.Message}");
        }
        finally
        {
            fileData?.Stream?.Dispose();
            isBusy = false;
        }
    }

    /// <summary>
    /// Runs the Page Organizer Save As workflow. The organized PDF is delivered through the
    /// SaveAsRequested event.
    /// </summary>
    async void OnSaveAsClicked(object? sender, EventArgs e)
    {
        if (isBusy)
            return;

        try
        {
            isBusy = true;
            await pdfViewer.PageOrganizer.SaveAsAsync();
        }
        catch (Exception exception)
        {
            await ShowAlertAsync("Save As", $"Unable to save the document. {exception.Message}");
        }
        finally
        {
            isBusy = false;
        }
    }

    async void OnSaveAsRequested(object? sender, PageOrganizerSaveAsEventArgs e)
    {
        try
        {
            using MemoryStream stream = new(e.PdfData.ToArray());
            string? filePath = await FileService.SaveAsAsync(e.SuggestedFileName, stream);
            await ShowAlertAsync("Save As", $"The file is saved to {filePath}.");
        }
        catch (Exception exception)
        {
            await ShowAlertAsync("Save As", $"The file is not saved. {exception.Message}");
        }
    }

    Button CreateIconButton(string glyph, string automationId, EventHandler clicked)
    {
        Button button = new()
        {
            Text = glyph,
            FontFamily = IconFontFamily,
            FontSize = 20,
            WidthRequest = 40,
            HeightRequest = 40,
            Padding = 0,
            CornerRadius = 4,
            BackgroundColor = Colors.Transparent,
            BorderColor = Colors.Transparent,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            AutomationId = automationId
        };
        button.SetAppThemeColor(Button.TextColorProperty, Color.FromArgb("#49454F"), Color.FromArgb("#CAC4D0"));
        button.Clicked += clicked;
        return button;
    }

    /// <summary>
    /// Creates the Import Document action: the E7EA icon followed by the "Import Document" text.
    /// </summary>
    View CreateImportDocumentAction(double height, double textSize, Thickness padding)
    {
        Label icon = new()
        {
            Text = ImportDocumentGlyph,
            FontFamily = IconFontFamily,
            FontSize = 20,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true
        };
        Label text = new()
        {
            Text = "Import Document",
            FontSize = textSize,
            LineBreakMode = LineBreakMode.TailTruncation,
            VerticalOptions = LayoutOptions.Center,
            InputTransparent = true
        };
        icon.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#49454F"), Color.FromArgb("#CAC4D0"));
        text.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#1C1B1F"), Color.FromArgb("#E6E1E5"));

        Grid action = new()
        {
            HeightRequest = height,
            Padding = padding,
            ColumnSpacing = 6,
            VerticalOptions = LayoutOptions.Center,
            BackgroundColor = Colors.Transparent,
            AutomationId = "PageOrganizerSampleImportDocument",
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Star }
            }
        };
        action.Add(icon, 0, 0);
        action.Add(text, 1, 0);
        SemanticProperties.SetDescription(action, "Import Document");

        TapGestureRecognizer tap = new();
        tap.Tapped += OnImportDocumentTapped;
        action.GestureRecognizers.Add(tap);
        return action;
    }

    static async Task ShowAlertAsync(string title, string message)
    {
        Page? page = Application.Current?.Windows[0].Page;
        if (page != null)
            await page.DisplayAlertAsync(title, message, "OK");
    }
}
