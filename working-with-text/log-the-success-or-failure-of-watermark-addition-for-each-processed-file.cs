using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for processed files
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
        string[] files = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in files)
        {
            string fileName = Path.GetFileName(inputPath);
            string outputPath = Path.Combine(outputFolder, fileName);

            try
            {
                // Load the diagram
                Diagram diagram = new Diagram(inputPath);

                // Add watermark to each page
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Add watermark text covering the full page
                    // Note: Use positional arguments as per Aspose.Diagram API
                    page.AddText(
                        0,               // pinX
                        0,               // pinY
                        pageWidth,       // width
                        pageHeight,      // height
                        "Watermark",     // text
                        "Calibri",       // fontName
                        "#a5a5a5",       // fontColor
                        0.25);           // fontSize (in inches)
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);

                // Log success
                Console.WriteLine($"Watermark added to {fileName}: Success");
            }
            catch (Exception ex)
            {
                // Log failure with error details
                Console.Error.WriteLine($"Watermark added to {fileName}: Failed - {ex.Message}");
            }
        }
    }
}