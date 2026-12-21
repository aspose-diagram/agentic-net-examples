using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Use the first page as the reference size (base dimensions)
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            Page referencePage = diagram.Pages[0];
            double baseWidth = referencePage.PageSheet.PageProps.PageWidth.Value;
            double baseHeight = referencePage.PageSheet.PageProps.PageHeight.Value;

            // Iterate through each page and scale shapes proportionally to the page size
            foreach (Page page in diagram.Pages)
            {
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Calculate scaling factors relative to the base page dimensions
                double widthScale = pageWidth / baseWidth;
                double heightScale = pageHeight / baseHeight;

                // Scale each shape on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Scale shape size
                    shape.XForm.Width.Value *= widthScale;
                    shape.XForm.Height.Value *= heightScale;

                    // Scale shape position to keep layout proportional
                    shape.XForm.PinX.Value *= widthScale;
                    shape.XForm.PinY.Value *= heightScale;
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}