using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VDX files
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

        // Retrieve all VDX files from the input folder
        string[] vdxFiles = Directory.GetFiles(inputFolder, "*.vdx");

        // Process each VDX file
        foreach (string vdxPath in vdxFiles)
        {
            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(vdxPath);

                // Set orientation of every page to Portrait
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Portrait;
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Build the output PDF file path
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(vdxPath);
                string pdfPath = Path.Combine(outputFolder, fileNameWithoutExt + ".pdf");

                // Save the diagram as PDF
                diagram.Save(pdfPath, pdfOptions);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{vdxPath}': {ex.Message}");
            }
        }
    }
}