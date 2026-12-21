using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Parse command‑line arguments with fallback defaults
        string inputFolder = args.Length > 0 ? args[0] : "input";
        string outputFolder = args.Length > 1 ? args[1] : "output";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Process each Visio file in the input folder
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");
        foreach (string inputPath in visioFiles)
        {
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Build the output file path with the same name but .pdf extension
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
                    string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".pdf");

                    // Save the diagram as PDF
                    diagram.Save(outputPath, SaveFileFormat.Pdf);
                    Console.WriteLine($"Converted '{inputPath}' to '{outputPath}'.");
                }
            }
            catch (Exception ex)
            {
                // Report any errors that occur during conversion
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}