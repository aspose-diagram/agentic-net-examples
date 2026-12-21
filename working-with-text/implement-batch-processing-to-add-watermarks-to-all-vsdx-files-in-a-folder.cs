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

        // Get all .vsdx files in the input folder
        string[] files = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string filePath in files)
        {
            // Determine output file path
            string fileName = Path.GetFileName(filePath);
            string outputPath = Path.Combine(outputFolder, fileName);

            try
            {
                // Load the Visio diagram
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Iterate through each page to add a full‑page watermark
                    foreach (Page page in diagram.Pages)
                    {
                        // Retrieve page dimensions
                        double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                        double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                        // Add a text shape that covers the whole page
                        Shape watermarkShape = page.AddText(0, 0, pageWidth, pageHeight, "Watermark");

                        // Optional: customize the watermark text (font, size, color, rotation)
                        // Example: set font size and color
                        // Note: Font name, color, and rotation can be set via shape's Text and Char cells if needed.
                    }

                    // Save the modified diagram to the output folder
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}