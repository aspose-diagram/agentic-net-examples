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
            try
            {
                // Load diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Iterate through each page
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through each shape on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Skip deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Check if the shape's name matches "Arrow" (case-insensitive)
                            if (!string.IsNullOrEmpty(shape.NameU) &&
                                string.Equals(shape.NameU, "Arrow", StringComparison.OrdinalIgnoreCase))
                            {
                                // Rotate the shape by 90 degrees
                                shape.XForm.Angle.Value = 90.0;
                            }
                        }
                    }

                    // Prepare output file path
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Save the modified diagram in the same format
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during processing of a file
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}