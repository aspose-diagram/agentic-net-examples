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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page of the diagram
                Page page = diagram.Pages[0];

                // Add a new rectangle shape to the page
                // Parameters: PinX, PinY, master name, isCalculate flag
                long shapeId = page.AddShape(2.0, 2.0, "Rectangle", false);

                // Retrieve the newly added shape from the Shapes collection
                Shape shape = page.Shapes.GetShape(shapeId);

                // Modify the shape's fill color
                shape.Fill.FillForegnd.Value = "#FF0000";

                // Update the shape's text
                shape.Text.Value.Clear();
                shape.Text.Value.Add(new Txt("Added Shape"));

                // Refresh shape data to ensure changes are applied
                shape.RefreshData();

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Modified shape added and diagram saved.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}