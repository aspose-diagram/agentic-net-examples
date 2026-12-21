using System;
using System.IO;
using System.Text.Json;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input, output and configuration file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";
        string configPath = "appsettings.json";

        // Verify that the input diagram file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify that the configuration file exists.
        if (!File.Exists(configPath))
        {
            Console.Error.WriteLine($"Configuration file does not exist: {configPath}");
            return;
        }

        // Load configuration to determine whether progress logging is enabled.
        bool enableProgressLogging = false;
        try
        {
            string json = File.ReadAllText(configPath);
            using JsonDocument doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("EnableProgressLogging", out JsonElement prop))
            {
                if (prop.ValueKind == JsonValueKind.True)
                    enableProgressLogging = true;
                else if (prop.ValueKind == JsonValueKind.False)
                    enableProgressLogging = false;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to read configuration: {ex.Message}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Prepare PDF save options.
            PdfSaveOptions pdfOptions = new PdfSaveOptions();

            // Assign progress logger if enabled via configuration.
            if (enableProgressLogging)
            {
                pdfOptions.PageSavingCallback = new ProgressLogger();
            }

            // Save the diagram as PDF using the configured options.
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram processing: {ex.Message}");
        }
    }
}

// Implements IPageSavingCallback to log progress of each page being saved.
class ProgressLogger : IPageSavingCallback
{
    public void PageStartSaving(PageStartSavingArgs args)
    {
        Console.WriteLine($"Starting to save page {args.PageIndex + 1} of {args.PageCount}...");
    }

    public void PageEndSaving(PageEndSavingArgs args)
    {
        Console.WriteLine($"Finished saving page {args.PageIndex + 1} of {args.PageCount}.");
    }
}