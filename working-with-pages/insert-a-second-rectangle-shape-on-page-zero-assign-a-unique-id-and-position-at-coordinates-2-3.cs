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
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram does not contain any pages.");
                    return;
                }

                // Get the first page (page zero)
                Page page = diagram.Pages[0];

                // Add a rectangle shape at coordinates (PinX=2, PinY=3)
                // The master name for a rectangle is "Rectangle"
                // The fourth parameter (isCalculate) is set to false
                long shapeId = page.AddShape(2.0, 3.0, "Rectangle", false);

                // Retrieve the newly added shape for further use
                Shape newShape = page.Shapes.GetShape(shapeId);

                // Output the unique ID of the added shape
                Console.WriteLine($"Added rectangle shape with ID: {newShape.ID}");

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Diagram saved successfully.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}