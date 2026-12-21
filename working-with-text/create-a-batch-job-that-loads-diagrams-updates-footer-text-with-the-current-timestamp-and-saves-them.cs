using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing diagrams to process
        string inputFolder = "input";
        // Output folder where updated diagrams will be saved
        string outputFolder = "output";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder (VSDX format)
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in diagramFiles)
        {
            // Determine the output file path (same file name in the output folder)
            string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

            try
            {
                // Load the diagram from the input file
                Diagram diagram = new Diagram(inputPath);

                // Update the right footer with the current timestamp
                diagram.HeaderFooter.FooterRight = $"Generated on {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

                // Save the updated diagram to the output path in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                // Log any errors that occur during processing of this file
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}