using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output diagram paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Font folder and fallback font name
        string fontFolder = "fonts";
        string defaultFont = "Arial";

        // Verify the input diagram exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify the font folder exists
        if (!Directory.Exists(fontFolder))
        {
            Console.Error.WriteLine($"Font folder does not exist: {fontFolder}");
            return;
        }

        try
        {
            // Configure font sources for rendering.
            // NOTE: Aspose.Diagram does not expose a FontCacheSize property.
            // TODO: If a future version adds FontCacheSize support, set it here.
            FontConfigs.SetFontFolder(fontFolder, true);
            FontConfigs.DefaultFontName = defaultFont;

            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Save the diagram after configuring fonts
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}