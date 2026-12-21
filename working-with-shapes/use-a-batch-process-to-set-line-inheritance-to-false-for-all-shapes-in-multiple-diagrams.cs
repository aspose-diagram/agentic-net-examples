using System;
using System.IO;
using Aspose.Diagram;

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

        foreach (string inputPath in diagramFiles)
        {
            // Determine output file path (same file name in output folder)
            string fileName = Path.GetFileName(inputPath);
            string outputPath = Path.Combine(outputFolder, fileName);

            try
            {
                // Load the diagram
                Diagram diagram = new Diagram(inputPath);

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Disable line inheritance by assigning current line color to itself
                        // (this breaks inheritance while keeping the visual appearance)
                        shape.Line.LineColor.Value = shape.Line.LineColor.Value;

                        // Optionally, also break inheritance for other line properties
                        shape.Line.LineWeight.Value = shape.Line.LineWeight.Value;
                        shape.Line.LinePattern.Value = shape.Line.LinePattern.Value;
                        shape.Line.BeginArrow.Value = shape.Line.BeginArrow.Value;
                        shape.Line.EndArrow.Value = shape.Line.EndArrow.Value;
                    }
                }

                // Save the modified diagram to the output folder
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Processed and saved: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}