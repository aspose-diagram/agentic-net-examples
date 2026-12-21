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
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Obtain the first page, or create a new one if the diagram has no pages
                Page page;
                if (diagram.Pages.Count > 0)
                {
                    page = diagram.Pages[0];
                }
                else
                {
                    // Create a new blank page and add it to the diagram
                    Page newPage = new Page();
                    diagram.Pages.Add(newPage);
                    page = newPage;
                }

                // Insert a rectangle shape at position (2,2) using the built‑in "Rectangle" master
                double pinX = 2.0;
                double pinY = 2.0;
                string masterName = "Rectangle";
                long shapeId = page.AddShape(pinX, pinY, masterName);

                // Retrieve the newly added shape for modification
                Shape shape = page.Shapes.GetShape(shapeId);

                // Set fill pattern to solid (value 1)
                shape.Fill.FillPattern.Value = 1;

                // Apply teal fill color using hexadecimal RGB value (#008080)
                shape.Fill.FillForegnd.Value = "#008080";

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