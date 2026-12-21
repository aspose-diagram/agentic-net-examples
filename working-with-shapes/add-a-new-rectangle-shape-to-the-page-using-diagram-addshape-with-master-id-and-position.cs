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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the existing Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Retrieve the first page (page index 0)
                Page page = diagram.Pages[0];

                // Find the master named "Rectangle"
                Master rectangleMaster = null;
                foreach (Master m in diagram.Masters)
                {
                    if (string.Equals(m.Name, "Rectangle", StringComparison.OrdinalIgnoreCase))
                    {
                        rectangleMaster = m;
                        break;
                    }
                }

                if (rectangleMaster == null)
                {
                    Console.Error.WriteLine("Rectangle master not found in the diagram.");
                    return;
                }

                // Add a new rectangle shape using the master name (as per available API)
                // Position: PinX = 2.0, PinY = 2.0 on page index 0
                long shapeId = diagram.AddShape(2.0, 2.0, rectangleMaster.Name, 0);

                // Retrieve the newly added shape for any further customization (optional)
                Shape newShape = page.Shapes.GetShape(shapeId);
                // Example: set the shape's width and height (optional)
                newShape.XForm.Width.Value = 1.5;
                newShape.XForm.Height.Value = 1.0;

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}