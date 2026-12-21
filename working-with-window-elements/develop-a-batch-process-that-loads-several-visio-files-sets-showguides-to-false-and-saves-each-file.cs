using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for processed Visio files
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files (VSDX) in the input folder
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in visioFiles)
        {
            try
            {
                // Load the Visio diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Ensure there is at least one window to modify
                    if (diagram.Windows.Count > 0)
                    {
                        // Set ShowGuides to false for the first window
                        diagram.Windows[0].ShowGuides = BOOL.False;
                    }

                    // Build output file path preserving the original file name
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Save the modified diagram back to VSDX format
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during processing of the current file
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}