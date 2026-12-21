using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output HTML files
        string outputWithTooltipsPath = "output_with_tooltips.html";
        string outputWithoutTooltipsPath = "output_without_tooltips.html";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // ---------- Save with default options (tooltips are included by default) ----------
                HTMLSaveOptions htmlOptionsWithTooltips = new HTMLSaveOptions();
                // NOTE: As of the current Aspose.Diagram API, there is no explicit property
                // on HTMLSaveOptions to enable/disable shape tooltips. The default behavior
                // includes tooltips. This placeholder demonstrates where such a setting
                // would be applied if it existed.
                // TODO: Replace with the appropriate property when supported by the library.
                diagram.Save(outputWithTooltipsPath, htmlOptionsWithTooltips);
                Console.WriteLine($"Diagram saved (tooltips expected) to: {outputWithTooltipsPath}");

                // ---------- Save with options that may affect tooltip visibility ----------
                HTMLSaveOptions htmlOptionsWithoutTooltips = new HTMLSaveOptions();
                // As a workaround, we can modify other HTML export switches.
                // For example, disabling the toolbar may reduce UI elements, but does not
                // guarantee removal of tooltips.
                htmlOptionsWithoutTooltips.SaveToolBar = false;
                // TODO: If a future version adds an ExportShapeTooltips (or similar) property,
                // set it to BOOL.False here.
                diagram.Save(outputWithoutTooltipsPath, htmlOptionsWithoutTooltips);
                Console.WriteLine($"Diagram saved (tooltips may be omitted) to: {outputWithoutTooltipsPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}