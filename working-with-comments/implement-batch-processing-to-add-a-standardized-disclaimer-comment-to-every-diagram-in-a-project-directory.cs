using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio diagrams
        string inputFolder = "input";
        // Output folder where modified diagrams will be saved
        string outputFolder = "output";
        // Standardized disclaimer text to add as a comment
        string disclaimer = "This diagram is confidential and intended for internal use only.";

        // Verify that the input folder exists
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
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Iterate over each page in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        // Add a page-level comment at coordinates (0,0)
                        page.AddComment(0.0, 0.0, disclaimer);
                    }

                    // Determine the output file path
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Save the modified diagram in VSDX format
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                // Write any processing errors to the error console
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}