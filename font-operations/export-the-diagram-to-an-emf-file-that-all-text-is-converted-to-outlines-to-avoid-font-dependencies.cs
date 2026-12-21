using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output EMF file path
        string outputPath = "output.emf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure image save options for EMF format
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Emf);

                // Set EMF render setting (choose EmfOnly to produce standard EMF)
                saveOptions.EmfRenderSetting = EmfRenderSetting.EmfOnly;

                // NOTE: Aspose.Diagram does not provide a direct option to convert text to outlines
                // for EMF export. The EMF format will retain text as vector glyphs, which typically
                // does not depend on external fonts when rendered by supporting applications.

                // Save the diagram as EMF
                diagram.Save(outputPath, saveOptions);
                Console.WriteLine($"Diagram exported to EMF: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}