using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output folders.
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify the input folder exists.
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        // Retrieve all Visio files to process.
        string[] fileArray = Directory.GetFiles(inputFolder, "*.vsdx");
        List<string> files = new List<string>(fileArray);

        // Process each diagram in parallel.
        Parallel.ForEach(files, filePath =>
        {
            try
            {
                // Load the diagram inside a using block.
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Apply the preset theme to every page.
                    foreach (Page page in diagram.Pages)
                    {
                        page.PresetTheme = PresetThemeValue.Bubble;
                        page.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                    }

                    // Build the output file path.
                    string fileName = Path.GetFileName(filePath);
                    string outputPath = Path.Combine(outputFolder, fileName);

                    // Save the modified diagram.
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during processing.
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        });
    }
}