using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VSDX files
        string inputFolder = "input";
        // Output folder where modified files will be saved
        string outputFolder = "output";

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
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Iterate through each page
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through each shape on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Process only connector shapes (1‑D shapes) that are not deleted
                            if (shape.OneD && shape.Del == BOOL.False)
                            {
                                // Set the connector's jump style to page default (no jumps)
                                shape.Layout.ConLineJumpStyle.Value = ConLineJumpStyleValue.PageDefault;
                            }
                        }
                    }

                    // Build output file path preserving the original file name
                    string fileName = Path.GetFileName(inputPath);
                    string outputPath = Path.Combine(outputFolder, fileName);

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