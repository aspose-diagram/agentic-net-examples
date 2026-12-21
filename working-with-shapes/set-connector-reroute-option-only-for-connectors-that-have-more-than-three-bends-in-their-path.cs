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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Process only connector shapes (1‑D shapes with a layout)
                    if (shape.OneD && shape.Layout != null)
                    {
                        int segmentCount = 0;

                        // Ensure geometry data is present before accessing
                        if (shape.Geoms != null && shape.Geoms.Count > 0 &&
                            shape.Geoms[0].CoordinateCol != null &&
                            shape.Geoms[0].CoordinateCol.LineToCol != null)
                        {
                            // Number of line segments in the first geometry
                            segmentCount = shape.Geoms[0].CoordinateCol.LineToCol.Count;
                        }

                        // Bends are segments minus one
                        int bends = segmentCount - 1;

                        // Enable rerouting for connectors with more than three bends
                        if (bends > 3)
                        {
                            shape.Layout.ConFixedCode.Value = ConFixedCodeValue.RerouteFreely;
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}