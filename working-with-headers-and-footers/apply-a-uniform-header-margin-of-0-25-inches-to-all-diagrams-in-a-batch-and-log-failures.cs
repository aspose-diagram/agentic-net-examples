using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for processed files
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
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in visioFiles)
        {
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Set uniform header margin to 0.25 inches
                    diagram.HeaderFooter.HeaderMargin.Value = 0.25;

                    // Prepare output file path (same file name in output folder)
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Save the updated diagram
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                // Log any failures for this file
                Console.Error.WriteLine($"Failed to process '{inputPath}': {ex.Message}");
            }
        }
    }
}