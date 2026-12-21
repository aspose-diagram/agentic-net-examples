using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing diagram files
        string inputFolder = "input";
        // Output folder for processed diagrams
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Process each diagram file
        foreach (string inputPath in diagramFiles)
        {
            try
            {
                // Load diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Apply the preset theme to every shape on every page
                    foreach (Page page in diagram.Pages)
                    {
                        foreach (Shape shape in page.Shapes)
                        {
                            // Set preset theme and variant (write‑only properties)
                            shape.PresetTheme = PresetThemeValue.Bubble;
                            shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                        }
                    }

                    // Determine output file path
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Save the modified diagram
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during processing of a file
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}