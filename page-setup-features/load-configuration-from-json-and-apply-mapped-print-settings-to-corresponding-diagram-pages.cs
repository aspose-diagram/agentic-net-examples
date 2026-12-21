using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;
using Aspose.Diagram.Printing;
using Aspose.Diagram.Saving;

class Program
{
    // DTO for page print configuration loaded from JSON.
    private class PagePrintConfig
    {
        public string PageName { get; set; } = "";
        public double? ScaleX { get; set; }
        public double? ScaleY { get; set; }
        public double? FitToSheetAcross { get; set; }
        public double? FitToSheetDown { get; set; }
        public double? MarginLeft { get; set; }
        public double? MarginRight { get; set; }
        public double? MarginTop { get; set; }
        public double? MarginBottom { get; set; }
    }

    static void Main(string[] args)
    {
        // Input Visio diagram.
        string inputPath = "input.vsdx";
        // JSON configuration file.
        string jsonPath = "config.json";
        // Output Visio diagram after applying settings.
        string outputPath = "output.vsdx";

        // Verify input files exist.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {jsonPath}");
            return;
        }

        // Load JSON configuration.
        List<PagePrintConfig> configs;
        try
        {
            string jsonContent = File.ReadAllText(jsonPath);
            configs = JsonSerializer.Deserialize<List<PagePrintConfig>>(jsonContent) ?? new List<PagePrintConfig>();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to read or parse JSON configuration: {ex.Message}");
            return;
        }

        // Load the diagram and apply print settings.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // Find a matching configuration by page name (case‑insensitive).
                    PagePrintConfig? cfg = configs.Find(c => string.Equals(c.PageName, page.Name, StringComparison.OrdinalIgnoreCase));
                    if (cfg == null)
                        continue; // No settings for this page.

                    // Access the PrintProps object for the current page.
                    PrintProps printProps = page.PageSheet.PrintProps;

                    // Apply scaling factors if provided.
                    if (cfg.ScaleX.HasValue)
                        printProps.ScaleX.Value = (int)cfg.ScaleX.Value; // Cast to int because ScaleX expects an integer value.
                    if (cfg.ScaleY.HasValue)
                        printProps.ScaleY.Value = (int)cfg.ScaleY.Value; // Cast to int because ScaleY expects an integer value.

                    // Apply Fit‑to‑Sheet settings if any dimension is provided.
                    if (cfg.FitToSheetAcross.HasValue || cfg.FitToSheetDown.HasValue)
                    {
                        // Enable Fit‑to‑Sheet.
                        printProps.OnPage.Value = BOOL.True;

                        if (cfg.FitToSheetAcross.HasValue)
                            printProps.PagesX.Value = (int)cfg.FitToSheetAcross.Value; // Cast to int.
                        if (cfg.FitToSheetDown.HasValue)
                            printProps.PagesY.Value = (int)cfg.FitToSheetDown.Value; // Cast to int.
                    }

                    // Apply page margins if provided (values are in inches).
                    if (cfg.MarginLeft.HasValue)
                        printProps.PageLeftMargin.Value = cfg.MarginLeft.Value;
                    if (cfg.MarginRight.HasValue)
                        printProps.PageRightMargin.Value = cfg.MarginRight.Value;
                    if (cfg.MarginTop.HasValue)
                        printProps.PageTopMargin.Value = cfg.MarginTop.Value;
                    if (cfg.MarginBottom.HasValue)
                        printProps.PageBottomMargin.Value = cfg.MarginBottom.Value;
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
