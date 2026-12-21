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

            // Flag to indicate whether a connector was processed
            bool connectorModified = false;

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Identify a connector shape (OneD shapes are connectors)
                    if (shape.OneD)
                    {
                        // Ensure the shape has at least one geometry
                        if (shape.Geoms.Count > 0)
                        {
                            // Access the first geometry
                            Geom firstGeom = shape.Geoms[0];

                            // Ensure the geometry has a LineTo collection with at least one entry
                            if (firstGeom.CoordinateCol.LineToCol.Count > 0)
                            {
                                // Remove the first LineTo entry
                                firstGeom.CoordinateCol.LineToCol.RemoveAt(0);
                                connectorModified = true;
                                // Exit after modifying the first connector found
                                break;
                            }
                        }
                    }
                }

                if (connectorModified)
                    break;
            }

            if (!connectorModified)
            {
                Console.WriteLine("No connector shape with geometry entries was found.");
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