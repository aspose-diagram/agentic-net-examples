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

        // Pre-calculate 30-degree rotation in radians (TxtAngle expects radians)
        double angleRad = (Math.PI / 180) * 30.0;

        // Get all Visio files in the input folder (adjust extension as needed)
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in visioFiles)
        {
            // Determine output file path (same file name in output folder)
            string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

            try
            {
                // Load the Visio diagram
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

                        // Apply 30-degree text rotation to the shape's text block
                        shape.TextXForm.TxtAngle.Value = angleRad;
                    }
                }

                // Save the modified diagram preserving the original format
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