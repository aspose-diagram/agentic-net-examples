using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Input and output folder paths
        string inputFolder = "input";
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
                    // Configure auto-spacing options
                    AutoSpaceOptions options = new AutoSpaceOptions();
                    options.DistanceInHorizontal = 0.5;
                    options.DistanceInVertical = 0.5;

                    // Apply auto-spacing to every page in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        page.AutoSpaceShapes(page.Shapes, options);
                    }

                    // Determine output file path
                    string fileName = Path.GetFileName(inputPath);
                    string outputPath = Path.Combine(outputFolder, fileName);

                    // Save the updated diagram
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