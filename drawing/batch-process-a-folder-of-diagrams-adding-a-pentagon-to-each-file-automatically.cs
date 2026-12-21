using System;
using System.IO;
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

        // Get all Visio files in the input folder.
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Process each diagram file.
        foreach (string inputPath in diagramFiles)
        {
            try
            {
                // Load the diagram inside a using block.
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Iterate through each page in the diagram.
                    foreach (Aspose.Diagram.Page page in diagram.Pages)
                    {
                        // Define pentagon vertices (in inches) and close the shape by repeating the first point.
                        double[] pentagonPoints = new double[]
                        {
                            1.0, 1.0,   // Point 1
                            2.0, 0.0,   // Point 2
                            3.0, 1.0,   // Point 3
                            2.5, 2.0,   // Point 4
                            1.5, 2.0,   // Point 5
                            1.0, 1.0    // Close back to Point 1
                        };

                        // Draw the pentagon on the current page.
                        page.DrawPolyline(pentagonPoints);
                    }

                    // Build the output file path.
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Save the modified diagram in VSDX format.
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur while processing the file.
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}