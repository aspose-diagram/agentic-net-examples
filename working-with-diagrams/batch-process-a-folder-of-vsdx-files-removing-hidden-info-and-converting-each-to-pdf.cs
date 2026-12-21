using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VSDX files
        string inputFolder = "input";
        // Output folder for generated PDFs
        string outputFolder = "output";

        // Verify that the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Retrieve all VSDX files from the input folder
        string[] files = Directory.GetFiles(inputFolder, "*.vsdx");

        // Process each diagram file
        foreach (string inputPath in files)
        {
            // Construct the output PDF file path
            string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(inputPath) + ".pdf");

            try
            {
                // Load the diagram within a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Remove hidden information: shapes and masters
                    diagram.RemoveHiddenInformation((int)(RemoveHiddenInfoItem.Shapes | RemoveHiddenInfoItem.Masters));

                    // Configure PDF save options
                    PdfSaveOptions pdfOptions = new PdfSaveOptions
                    {
                        // Do not export hidden pages
                        ExportHiddenPage = false,
                        // High resolution for raster images embedded in PDF
                        HorizontalResolution = 300,
                        VerticalResolution = 300,
                        JpegQuality = 100
                    };

                    // Save the cleaned diagram as PDF
                    diagram.Save(outputPath, pdfOptions);
                }

                Console.WriteLine($"Successfully processed: {inputPath}");
            }
            catch (Exception ex)
            {
                // Log any errors that occur during processing
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}