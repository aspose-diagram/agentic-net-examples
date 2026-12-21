using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output folder paths
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify that the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Uniform paragraph margin (in inches) to apply to all shapes
        double uniformMargin = 0.2;

        // Get all VSDX files in the input folder
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in diagramFiles)
        {
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Iterate through each page in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through each shape on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Iterate through each paragraph of the shape
                            for (int i = 0; i < shape.Paras.Count; i++)
                            {
                                // Set left and right indent (margin) uniformly
                                shape.Paras[i].IndLeft.Value = uniformMargin;
                                shape.Paras[i].IndRight.Value = uniformMargin;
                            }
                        }
                    }

                    // Build the output file path preserving the original file name
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Save the modified diagram in VSDX format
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