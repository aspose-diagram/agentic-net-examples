using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for updated Visio files
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder (VSDX format)
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in visioFiles)
        {
            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(inputPath);

                // Retrieve the document title
                string title = diagram.DocumentProps.Title;

                // Set the left header text to the document title
                diagram.HeaderFooter.HeaderLeft = title;

                // Build the output file path (same file name, different folder)
                string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                // Save the updated diagram in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                // Log any errors that occur while processing this file
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}