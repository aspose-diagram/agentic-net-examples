using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output PDF file paths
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
            // Load the Visio diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram contains at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram does not contain any pages.");
                return;
            }

            // Get the first page (you can change the index to target a different page)
            Page page = diagram.Pages[0];

            // Ensure the page contains at least one shape
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The selected page does not contain any shapes.");
                return;
            }

            // Retrieve the first shape on the page (replace with specific logic if needed)
            Shape shape = page.Shapes[0];

            // Export the selected shape to a high‑resolution PDF.
            // The ToPdf method uses the internal rendering engine which outputs at print quality.
            shape.ToPdf(outputPdfPath);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}