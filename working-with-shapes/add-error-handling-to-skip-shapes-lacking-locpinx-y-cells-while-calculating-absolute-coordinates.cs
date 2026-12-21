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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        try
                        {
                            // Skip shapes that do not have LocPinX or LocPinY defined
                            if (shape.XForm.LocPinX == null || shape.XForm.LocPinY == null)
                            {
                                Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.ID} lacks LocPinX/Y cells. Skipping.");
                                continue;
                            }

                            // Calculate absolute coordinates (simple example)
                            double absoluteX = shape.XForm.PinX.Value + shape.XForm.LocPinX.Value;
                            double absoluteY = shape.XForm.PinY.Value + shape.XForm.LocPinY.Value;

                            // Output the calculated coordinates
                            Console.WriteLine($"Shape ID {shape.ID} on page {page.ID}: Absolute X = {absoluteX}, Y = {absoluteY}");
                        }
                        catch (Exception exShape)
                        {
                            // Handle unexpected errors for individual shapes
                            Console.Error.WriteLine($"Error processing shape ID {shape.ID} on page {page.ID}: {exShape.Message}");
                        }
                    }
                }

                // Save the diagram (no modifications made, just demonstrating save)
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Handle errors related to loading or saving the diagram
            Console.Error.WriteLine($"Diagram processing failed: {ex.Message}");
        }
    }
}