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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Ensure the page has at least one shape (the triangle)
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The page contains no shapes to center.");
                    return;
                }

                // Retrieve the first shape (assumed to be the triangle)
                Shape triangle = null;
                foreach (Shape s in page.Shapes)
                {
                    triangle = s;
                    break;
                }

                if (triangle == null)
                {
                    Console.Error.WriteLine("Failed to retrieve the triangle shape.");
                    return;
                }

                // Get page dimensions (in inches)
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Center the triangle by setting its PinX and PinY to the page center
                triangle.XForm.PinX.Value = pageWidth / 2.0;
                triangle.XForm.PinY.Value = pageHeight / 2.0;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}