using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VSDX files
        string inputFolder = "input";
        // Output folder for processed VSDX files
        string outputFolder = "output";
        // Desired width for target shapes (in inches)
        double targetWidth = 2.0;

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all VSDX files in the input folder
        string[] files = Directory.GetFiles(inputFolder, "*.vsdx");
        foreach (string inputPath in files)
        {
            try
            {
                // Load the diagram
                Diagram diagram = new Diagram(inputPath);

                // Iterate through each page
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify target shapes by name (adjust the condition as needed)
                        if (shape.NameU != null && shape.NameU.Equals("TargetShape", StringComparison.OrdinalIgnoreCase))
                        {
                            // Set the shape's width to the predefined value
                            shape.XForm.Width.Value = targetWidth;
                        }
                    }
                }

                // Build output file path preserving original file name
                string fileName = Path.GetFileName(inputPath);
                string outputPath = Path.Combine(outputFolder, fileName);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}