using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page and one shape.
                if (diagram.Pages.Count > 0)
                {
                    Page firstPage = diagram.Pages[0];
                    if (firstPage.Shapes.Count > 0)
                    {
                        // Retrieve the first shape on the first page.
                        Shape shape = firstPage.Shapes[0];

                        // Create a new hyperlink that points to an external URL.
                        Hyperlink link = new Hyperlink();
                        link.Name = "ExternalLink";
                        link.Address.Value = "https://www.example.com";
                        // Open the link in a new window/tab.
                        link.NewWindow.Value = BOOL.True;

                        // Add the hyperlink to the shape's Hyperlinks collection.
                        shape.Hyperlinks.Add(link);
                    }
                }

                // Configure PDF save options.
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Export hidden pages if needed (set to false for typical scenarios).
                pdfOptions.ExportHiddenPage = false;
                // Set page range to export all pages.
                pdfOptions.PageIndex = 0;
                pdfOptions.PageCount = diagram.Pages.Count;

                // Save the diagram as a PDF with the configured options.
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine($"PDF exported successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}