using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        // Output Visio file
        string outputPath = "output.vsdx";
        // Target PDF file to open via hyperlink
        string pdfPath = "document.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                // Add a rectangle shape to the page (coordinates are in inches)
                long shapeId = page.AddShape(1.0, 1.0, 2.0, 1.0, "Rectangle");
                Shape shape = page.Shapes.GetShape(shapeId);

                // Create a new hyperlink that points to the PDF file
                Hyperlink link = new Hyperlink();
                link.Name = "PdfLink";
                link.Address.Value = pdfPath;
                // Open the hyperlink in a new browser window
                link.NewWindow.Value = BOOL.True;

                // Add the hyperlink to the shape's collection
                shape.Hyperlinks.Add(link);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}