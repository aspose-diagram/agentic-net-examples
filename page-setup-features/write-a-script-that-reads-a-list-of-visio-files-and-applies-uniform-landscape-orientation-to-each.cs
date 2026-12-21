using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder where modified files will be saved
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files (VSDX) from the input folder
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in visioFiles)
        {
            try
            {
                // Load the diagram
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Set each page's orientation to Landscape
                    foreach (Page page in diagram.Pages)
                    {
                        page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
                    }

                    // Determine output file path
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Save the modified diagram in the same format
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}