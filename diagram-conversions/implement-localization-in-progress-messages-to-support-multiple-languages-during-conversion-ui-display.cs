using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Language code for localization (e.g., "en" for English, "es" for Spanish)
        string language = "en";

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure PDF save options with a page-saving callback for progress reporting
            PdfSaveOptions saveOptions = new PdfSaveOptions();
            saveOptions.PageSavingCallback = new ProgressCallback(language);

            // Save the diagram to PDF while reporting progress
            diagram.Save(outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}

// Implements IPageSavingCallback to report conversion progress with localization support
class ProgressCallback : IPageSavingCallback
{
    private readonly string _language;
    private readonly Dictionary<string, (string start, string end)> _messages;

    public ProgressCallback(string language)
    {
        _language = language?.ToLowerInvariant() ?? "en";

        // Define localized messages for supported languages
        _messages = new Dictionary<string, (string start, string end)>(StringComparer.OrdinalIgnoreCase)
        {
            { "en", ("Saving page {0} of {1}...", "Finished page {0} of {1}.") },
            { "es", ("Guardando página {0} de {1}...", "Página {0} de {1} finalizada.") },
            // Additional languages can be added here
        };
    }

    public void PageStartSaving(PageStartSavingArgs args)
    {
        var msg = GetMessage(args.PageIndex, args.PageCount, isStart: true);
        Console.WriteLine(msg);
    }

    public void PageEndSaving(PageEndSavingArgs args)
    {
        var msg = GetMessage(args.PageIndex, args.PageCount, isStart: false);
        Console.WriteLine(msg);
    }

    private string GetMessage(int pageIndex, int pageCount, bool isStart)
    {
        if (!_messages.TryGetValue(_language, out var pair))
        {
            // Fallback to English if the requested language is not defined
            pair = _messages["en"];
        }

        string format = isStart ? pair.start : pair.end;
        // PageIndex is zero‑based; display as 1‑based for user friendliness
        return string.Format(format, pageIndex + 1, pageCount);
    }
}