using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input diagram, output diagram, and custom font folder paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";
        string fontFolder = "customfonts";

        // Verify that the input diagram file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify that the custom font folder exists.
        if (!Directory.Exists(fontFolder))
        {
            Console.Error.WriteLine($"Font folder does not exist: {fontFolder}");
            return;
        }

        try
        {
            // Configure Aspose.Diagram to search the custom font folder (including subfolders).
            FontConfigs.SetFontFolder(fontFolder, true);

            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Save the diagram after loading with the custom fonts applied.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine("Diagram processed and saved successfully.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}