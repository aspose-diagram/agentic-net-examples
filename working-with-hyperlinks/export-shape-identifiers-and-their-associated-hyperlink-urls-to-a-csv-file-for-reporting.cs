using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV report path
        string outputPath = "output.csv";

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

            // Prepare CSV writer
            using (StreamWriter writer = new StreamWriter(outputPath, false, Encoding.UTF8))
            {
                // Write CSV header
                writer.WriteLine("ShapeID,HyperlinkAddress");

                // Iterate through all pages
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];

                    // Iterate through all shapes on the page
                    for (int shapeIndex = 0; shapeIndex < page.Shapes.Count; shapeIndex++)
                    {
                        Shape shape = page.Shapes[shapeIndex];

                        // Ensure the shape has a Hyperlinks collection
                        if (shape.Hyperlinks != null)
                        {
                            // Iterate through each hyperlink of the shape
                            foreach (Hyperlink link in shape.Hyperlinks)
                            {
                                // Retrieve shape identifier and hyperlink address
                                long shapeId = shape.ID;
                                string address = link.Address?.Value ?? string.Empty;

                                // Write a CSV line
                                // Escape commas in address if necessary
                                string escapedAddress = address.Contains(",") ? $"\"{address.Replace("\"", "\"\"")}\"" : address;
                                writer.WriteLine($"{shapeId},{escapedAddress}");
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"Hyperlink report generated: {outputPath}");
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}