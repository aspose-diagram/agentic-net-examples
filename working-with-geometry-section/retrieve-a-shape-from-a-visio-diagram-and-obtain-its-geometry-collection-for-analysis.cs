using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram does not contain any pages.");
                    return;
                }

                // Get the first page.
                Page page = diagram.Pages[0];

                // Ensure the page contains at least one shape.
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page does not contain any shapes.");
                    return;
                }

                // Retrieve the first shape on the page.
                Shape shape = page.Shapes[0];

                // Output basic shape information.
                Console.WriteLine($"Shape ID: {shape.ID}");
                Console.WriteLine($"Shape NameU: {shape.NameU}");
                Console.WriteLine($"Shape Master Name: {(shape.Master != null ? shape.Master.Name : "None")}");

                // Access the Geometry (Geoms) collection of the shape.
                if (shape.Geoms == null || shape.Geoms.Count == 0)
                {
                    Console.WriteLine("The shape does not contain any geometry sections.");
                }
                else
                {
                    Console.WriteLine($"Geometry sections count: {shape.Geoms.Count}");

                    // Iterate over each geometry section.
                    for (int g = 0; g < shape.Geoms.Count; g++)
                    {
                        Geom geom = shape.Geoms[g];
                        Console.WriteLine($"  Geometry {g + 1}:");

                        // Each geometry has a collection of coordinates.
                        if (geom.CoordinateCol != null && geom.CoordinateCol.Count > 0)
                        {
                            Console.WriteLine($"    Coordinates count: {geom.CoordinateCol.Count}");

                            // Iterate over coordinates.
                            for (int c = 0; c < geom.CoordinateCol.Count; c++)
                            {
                                // The coordinate objects can be MoveTo, LineTo, etc.
                                object coordObj = geom.CoordinateCol[c];

                                if (coordObj is MoveTo moveTo)
                                {
                                    double x = moveTo.X.Value;
                                    double y = moveTo.Y.Value;
                                    Console.WriteLine($"      MoveTo {c + 1}: X = {x}, Y = {y}");
                                }
                                else if (coordObj is LineTo lineTo)
                                {
                                    double x = lineTo.X.Value;
                                    double y = lineTo.Y.Value;
                                    Console.WriteLine($"      LineTo {c + 1}: X = {x}, Y = {y}");
                                }
                                else
                                {
                                    Console.WriteLine($"      Unknown coordinate type at index {c + 1}");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("    No coordinates in this geometry.");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}