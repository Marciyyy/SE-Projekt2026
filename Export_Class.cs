using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
//using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
//using System.Reflection.Metadata;

namespace SoftwareEngineering_v1;

/// <summary>
/// PDF export engine for the SolarCheck weather/PV analysis (the "Gaini Code" from the UML).
///
/// Responsibility: PDF generation + management of the saved-reports store. It receives the
/// analysis objects in the constructor (exactly as the GUI builds it: address, pv, coordi,
/// result) and turns them into a clean PDF report.
///
/// The GUI hosts a list of saved reports ("Gespeicherte Prognosen") plus buttons. The contract:
///
///   Instance (needs the analysis data):
///     - write_pdf()             -> renders THIS analysis and stores it; returns the file path
///                                  (driven by the "Prognose speichern" button)
///     - GeneratePdfBytes()      -> renders the PDF in memory (no file I/O)
///     - SavePdf(string path)    -> renders + writes the PDF to a chosen path
///     - SuggestedFileName()     -> a sensible default file name
///
///   Static store operations (work on already-saved files, no analysis data needed):
///     - get_pdf_list()          -> the stored reports for the GUI list
///     - view_pdf(entry)         -> open a stored report ("ViewSingle_PDF")
///     - save_as_pdf(entry,path) -> copy a stored report to a user-chosen location ("SavePDF_As")
///     - delete_pdf(entry)       -> remove one stored report ("Pdf-Eintrag löschen")
///     - clear_pdf_list()        -> remove all stored reports ("Listen Reset")
/// </summary>
internal class Export_Class
{
    // Restrained, document-style palette: dark ink, grey, hairline. No fills or accent colours.
    private const string Ink = "#1B2A3A";       // headings, values, primary rule
    private const string Grey = "#6B7480";      // labels, secondary text
    private const string Hairline = "#D8DCE1";  // section + footer rules
    private const string FontFamily = "Segoe UI";

    // English, locale-independent formatting (period decimals, comma thousands, English months).
    private static readonly CultureInfo Fmt = CultureInfo.InvariantCulture;

    private readonly Adress_Class address;
    private readonly PV_Class pv;
    private readonly Coordinates_Class coordi;
    private readonly double result;
    private readonly string AdresseNeu;
    private readonly double Sonnenstunden;

    static Export_Class()
    {
        // QuestPDF Community licence (free for individuals / small teams — fits a student project).
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public Export_Class(string AdresseNeu, PV_Class pv, Coordinates_Class coordi, double result, double Sonnenstunden)
    {
        this.AdresseNeu = AdresseNeu;
        //this.address = address;
        this.pv = pv;
        this.coordi = coordi;
        this.result = result;
        this.Sonnenstunden = Sonnenstunden;

    }

    // ---- Saved-reports store -----------------------------------------------
    //
    // Generated reports live in one folder ("the store") and stay there until the user clears
    // the list. The GUI lists this folder in PdfSpeicherListBox and runs view / save-as / delete
    // on the selected entry. Those operations act on already-written files, so they are static —
    // only write_pdf, which renders a fresh report, needs an Export_Class instance.

    /// <summary>Folder holding the saved reports until the list is reset.</summary>
    public static string StoreDirectory { get; } =
        Path.Combine(AppContext.BaseDirectory, "SavedReports");

    /// <summary>
    /// Renders THIS analysis to a PDF, stores it in <see cref="StoreDirectory"/>, and returns the
    /// full path. Driven by the "Prognose speichern" button (replaces the old popup-opening aktion()).
    /// </summary>
    public string write_pdf()
    {
        Directory.CreateDirectory(StoreDirectory);
        string path = UniqueStorePath();
        SavePdf(path);
        return path;
    }

    /// <summary>The stored reports, newest first, for the "Gespeicherte Prognosen" list.</summary>
    public static IReadOnlyList<PdfEntry> get_pdf_list()
    {
        if (!Directory.Exists(StoreDirectory))
            return Array.Empty<PdfEntry>();

        return new DirectoryInfo(StoreDirectory)
            .GetFiles("*.pdf")
            .OrderByDescending(f => f.LastWriteTime)
            .Select(f => new PdfEntry(f.FullName, f.LastWriteTime))
            .ToList();
    }

    /// <summary>Opens a stored report in the OS default PDF viewer ("ViewSingle_PDF").</summary>
    public static void view_pdf(PdfEntry entry) =>
        Process.Start(new ProcessStartInfo(entry.FilePath) { UseShellExecute = true });

    /// <summary>Copies a stored report to a user-chosen location ("SavePDF_As").</summary>
    public static void save_as_pdf(PdfEntry entry, string destinationPath) =>
        File.Copy(entry.FilePath, destinationPath, overwrite: true);

    /// <summary>Deletes a single stored report ("Pdf-Eintrag löschen").</summary>
    public static void delete_pdf(PdfEntry entry) => File.Delete(entry.FilePath);

    /// <summary>Deletes every stored report ("Listen Reset").</summary>
    public static void clear_pdf_list()
    {
        foreach (var entry in get_pdf_list())
            File.Delete(entry.FilePath);
    }

    /// <summary>Renders the report and returns the raw PDF bytes (no file I/O).</summary>
    public byte[] GeneratePdfBytes() => BuildDocument().GeneratePdf();

    /// <summary>Renders the report and writes it to <paramref name="filePath"/>.</summary>
    public void SavePdf(string filePath) => BuildDocument().GeneratePdf(filePath);

    /// <summary>A sensible default file name, e.g. SolarCheck_Report_2026-06-06_1432.pdf.</summary>
    public string SuggestedFileName() =>
        $"SolarCheck_Report_{DateTime.Now.ToString("yyyy-MM-dd_HHmm", Fmt)}.pdf";

    /// <summary>
    /// A collision-proof path inside the store: suggested name at second precision, with a numeric
    /// suffix if two reports happen to land in the same second.
    /// </summary>
    private static string UniqueStorePath()
    {
        string baseName = $"SolarCheck_Report_{DateTime.Now.ToString("yyyy-MM-dd_HHmmss", Fmt)}";
        string path = Path.Combine(StoreDirectory, baseName + ".pdf");
        for (int counter = 2; File.Exists(path); counter++)
            path = Path.Combine(StoreDirectory, $"{baseName}_{counter}.pdf");
        return path;
    }

    // ---- PDF composition ---------------------------------------------------

    private IDocument BuildDocument()
    {
        var generatedOn = DateTime.Now.ToString("MMMM d, yyyy", Fmt);

        return Document.Create(doc =>
        {
            doc.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(50);
                page.MarginTop(38);
                page.MarginBottom(34);
                page.DefaultTextStyle(t => t.FontSize(10.5f).FontFamily(FontFamily).FontColor(Ink));

                ComposeHeader(page.Header(), generatedOn);
                ComposeContent(page.Content());
                ComposeFooter(page.Footer());
            });
        });
    }

    private void ComposeHeader(IContainer container, string generatedOn)
    {
        // Letterhead: wordmark left, report date right, a single firm rule beneath.
        container.Column(col =>
        {
            col.Item().PaddingBottom(10).Row(row =>
            {
                row.RelativeItem().AlignBottom()
                    .Text("SolarCheck").FontSize(15).Bold().FontColor(Ink).LetterSpacing(0.04f);

                row.RelativeItem().AlignRight().AlignBottom().Column(c =>
                {
                    c.Item().AlignRight().Text("REPORT DATE").FontSize(7.5f).FontColor(Grey).LetterSpacing(0.15f);
                    c.Item().AlignRight().PaddingTop(1).Text(generatedOn).FontSize(10).FontColor(Ink);
                });
            });

            col.Item().LineHorizontal(1.5f).LineColor(Ink);
        });
    }

    private void ComposeContent(IContainer container)
    {
        int modules = pv.getNrOfModules();
        int powerPerModule = pv.getPowerOfModules();

        container.PaddingTop(24).Column(col =>
        {
            // Title block.
            col.Item().Text("PV Energy Yield Report").FontSize(21).SemiBold().FontColor(Ink);
            col.Item().PaddingTop(3)
                .Text("Estimated annual photovoltaic energy yield for the configured system and location.")
                .FontSize(10).FontColor(Grey);

            // Stacked spec layout: Location (incl. coordinates), then PV System beneath it.
            // The section title + rule run full width; only the value rows are kept compact.
            col.Item().PaddingTop(28).Element(c => Section(c, "Location", new[]
            {
                ("Adresse", this.AdresseNeu),
                //("Street", $"{address.getStreet()} {address.getHousnr()}"),
                //("City", address.getCity()),
                //("Country", address.getCountry()),
                ("Latitude", coordi.getLatitude().ToString("F6", Fmt)),
                ("Longitude", coordi.getLongitude().ToString("F6", Fmt)),
                ("Sonnenstunden", this.Sonnenstunden.ToString("F6", Fmt)),
            }, rowsWidth: 320));

            col.Item().PaddingTop(22).Element(c => Section(c, "PV System", new[]
            {
                ("Number of modules", modules.ToString("N0", Fmt)),
                ("Total Power", $"{powerPerModule.ToString("N0", Fmt)} W"),
            }, rowsWidth: 320));

            // Headline figure: the report's payload, directly under the spec columns.
            col.Item().PaddingTop(26).LineHorizontal(1).LineColor(Hairline);
            col.Item().PaddingTop(14).Column(c =>
            {
                c.Item().Text("TOTAL ANNUAL ENERGY YIELD")
                    .FontSize(8.5f).Bold().FontColor(Grey).LetterSpacing(0.16f);
                c.Item().PaddingTop(4).Text(t =>
                {
                    t.Span(result.ToString("N1", Fmt)).FontSize(25).SemiBold().FontColor(Ink);
                    t.Span("  kWh / year").FontSize(12).FontColor(Grey);
                });
            });
        });
    }

    private void Section(IContainer container, string title, (string Label, string Value)[] rows,
        float? rowsWidth = null)
    {
        container.Column(col =>
        {
            col.Item().Text(title.ToUpperInvariant()).FontSize(9).Bold().FontColor(Ink).LetterSpacing(0.12f);
            col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Hairline);

            // Title + rule above span the full width; the value rows can be narrowed (rowsWidth)
            // so the label/value gap doesn't stretch across the whole page.
            var rowsItem = col.Item().PaddingTop(6);
            if (rowsWidth.HasValue)
                rowsItem = rowsItem.Width(rowsWidth.Value);

            rowsItem.Column(inner =>
            {
                foreach (var (label, value) in rows)
                {
                    inner.Item().PaddingVertical(3.5f).Row(r =>
                    {
                        r.RelativeItem().Text(label).FontColor(Grey);
                        r.RelativeItem().AlignRight().Text(value).SemiBold().FontColor(Ink);
                    });
                }
            });
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.Column(col =>
        {
            // Data sources, anchored at the bottom of the page. Full width so the provider
            // names have room.
            col.Item().Element(c => Section(c, "Data", new[]
            {
                ("Location API", "Nominatim"),
                ("Weather API", "Open-Meteo (Historical Weather API)"),
            }));

            // Page meta line.
            col.Item().PaddingTop(16).Row(row =>
            {
                row.RelativeItem().AlignBottom()
                    .Text("SolarCheck — PV Energy Yield Report").FontSize(8).FontColor(Grey);

                row.RelativeItem().AlignRight().AlignBottom().Text(t =>
                {
                    t.DefaultTextStyle(s => s.FontSize(8).FontColor(Grey));
                    t.Span("Page ");
                    t.CurrentPageNumber();
                    t.Span(" of ");
                    t.TotalPages();
                });
            });
        });
    }
}

