using System;
using System.IO;
using System.Linq;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing.Text;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output HTML file path
        string outputPath = "output.html";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Configure font folder to include system fonts
            string systemFontFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            FontConfigs.SetFontFolder(systemFontFolder, true);

            // Choose a web‑safe fallback font (Arial if available, otherwise Verdana)
            InstalledFontCollection installedFonts = new InstalledFontCollection();
            bool hasArial = installedFonts.Families.Any(f => f.Name.Equals("Arial", StringComparison.OrdinalIgnoreCase));
            string fallbackFont = hasArial ? "Arial" : "Verdana";
            FontConfigs.DefaultFontName = fallbackFont;

            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Set warning callback to capture font substitution warnings
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.WarningCallback = new FontWarningCallback();

                // Configure HTML export options
                htmlOptions.SaveAsSingleFile = true;   // Embed all resources into a single HTML file
                htmlOptions.SaveToolBar = false;       // Hide the toolbar for cleaner output
                htmlOptions.SaveTitle = true;          // Include the diagram title

                // Export the diagram to HTML
                diagram.Save(outputPath, htmlOptions);
            }

            Console.WriteLine($"Diagram successfully exported to HTML: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}

// Implementation of warning callback to log font substitution warnings
class FontWarningCallback : IWarningCallback
{
    public void Warning(WarningInfo info)
    {
        if (info.WarningType == WarningType.FontSubstitution)
        {
            Console.WriteLine($"Font substitution warning: {info.Description}");
        }
    }
}
