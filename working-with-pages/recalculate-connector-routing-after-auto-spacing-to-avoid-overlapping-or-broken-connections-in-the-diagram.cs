using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Prepare auto-spacing options
            AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
            autoSpaceOptions.DistanceInHorizontal = 0.5;
            autoSpaceOptions.DistanceInVertical = 0.5;

            // Perform auto-spacing on each page
            foreach (Page page in diagram.Pages)
            {
                page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
            }

            // Recalculate connector routing for each connector shape
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Identify dynamic connector shapes (1-D shapes)
                    if (shape.OneD)
                    {
                        // Set routing style to right-angle
                        shape.Layout.ShapeRouteStyle.Value = ShapeRouteStyleValue.RightAngle;

                        // Enable rerouting to avoid overlaps
                        shape.Layout.ConFixedCode.Value = ConFixedCodeValue.RerouteFreely;
                    }
                }
            }

            // Save the updated diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}