using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

        // Verify the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare to write the summary CSV
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    // Write CSV header
                    writer.WriteLine("ShapeID,Width,Height,ConnectionPoints");

                    // Iterate through all pages in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through all shapes on the current page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Skip deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Retrieve shape ID
                            long shapeId = shape.ID;

                            // Retrieve final width and height from the shape's XForm
                            double width = shape.XForm.Width.Value;
                            double height = shape.XForm.Height.Value;

                            // Count the number of connection points (Connections collection)
                            int connectionPoints = 0;
                            try
                            {
                                if (shape.Connections != null)
                                {
                                    connectionPoints = shape.Connections.Count;
                                }
                            }
                            catch
                            {
                                // If the Connections collection is unavailable, keep count as 0
                                connectionPoints = 0;
                            }

                            // Write the shape information as a CSV line
                            writer.WriteLine($"{shapeId},{width},{height},{connectionPoints}");
                        }
                    }
                }

                Console.WriteLine($"Summary CSV generated at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}