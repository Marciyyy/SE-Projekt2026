using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;

namespace SoftwareEngineering_v1;

/// <summary>
/// One saved report, as shown in the GUI list (PdfSpeicherListBox). Wraps the file path and its
/// timestamp; ToString() is the label the ListBox displays. The GUI casts a selected item back
/// to PdfEntry (instead of the old `int` placeholder) and hands it to Export_Class.view_pdf /
/// save_as_pdf / delete_pdf.
/// </summary>
internal class PdfEntry
{
    public string FilePath { get; }
    public DateTime CreatedAt { get; }
    public string FileName => Path.GetFileName(FilePath);

    public PdfEntry(string filePath, DateTime createdAt)
    {
        FilePath = filePath;
        CreatedAt = createdAt;
    }

    // What the user sees in the list, e.g. "Report vom 07.06.2026 um 14:32 Uhr".
    public override string ToString() =>
        $"Report vom {CreatedAt:dd.MM.yyyy} um {CreatedAt:HH:mm} Uhr";
}
