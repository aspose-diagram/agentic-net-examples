using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPdfPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram using a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a prefix based on the input file name (without extension)
                string prefix = Path.GetFileNameWithoutExtension(inputPath) + "_";

                // Iterate through all pages and shapes to rename each shape
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Prepend the derived prefix to the shape's NameU property
                        shape.NameU = prefix + shape.NameU;
                    }
                }

                // Set up PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                pdfOptions.ExportHiddenPage = false;

                // Save the modified diagram as a PDF file
                diagram.Save(outputPdfPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}