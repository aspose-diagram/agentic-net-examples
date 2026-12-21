using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for processed diagrams
        string outputFolder = "output";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files (VSDX) from the input folder
        string[] files = Directory.GetFiles(inputFolder, "*.vsdx");

        // Process each diagram file
        foreach (string inputPath in files)
        {
            try
            {
                // Load the diagram using a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Set the right footer to display the page number placeholder
                    diagram.HeaderFooter.FooterRight = "Page: &p";

                    // Optionally adjust the footer margin (in inches)
                    diagram.HeaderFooter.FooterMargin.Value = 0.5;

                    // Configure footer font properties
                    var footerFont = diagram.HeaderFooter.HeaderFooterFont;
                    footerFont.FaceName = "Arial";
                    footerFont.Height = 12;          // Font size
                    footerFont.Weight = 400;        // Normal weight
                    footerFont.Underline = BOOL.False;

                    // Set footer text color (optional)
                    diagram.HeaderFooter.HeaderFooterColor = Color.Black;

                    // Determine the output file path
                    string fileName = Path.GetFileName(inputPath);
                    string outputPath = Path.Combine(outputFolder, fileName);

                    // Save the modified diagram in VSDX format
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during processing
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}