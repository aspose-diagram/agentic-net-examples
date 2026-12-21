using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VSDX files
        string inputFolder = "input";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Get all VSDX files in the folder
        string[] files = Directory.GetFiles(inputFolder, "*.vsdx");

        // Process each diagram file
        foreach (string filePath in files)
        {
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Apply a uniform preset theme to every page
                    foreach (Page page in diagram.Pages)
                    {
                        page.PresetTheme = PresetThemeValue.Bubble;
                        page.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                    }

                    // Save the modified diagram back to the same file
                    diagram.Save(filePath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur while processing the file
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}