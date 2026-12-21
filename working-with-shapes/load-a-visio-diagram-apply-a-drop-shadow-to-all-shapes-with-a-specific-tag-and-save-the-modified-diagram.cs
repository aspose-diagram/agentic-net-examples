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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Tag name that identifies shapes to receive a drop shadow
        string tagName = "ApplyShadow";

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Check if the shape's NameU matches the specified tag
                        if (string.Equals(shape.NameU, tagName, StringComparison.OrdinalIgnoreCase))
                        {
                            // Apply a simple drop shadow
                            shape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple;
                            shape.Fill.ShdwForegnd.Value = "#000000";          // Shadow color (black)
                            shape.Fill.ShdwForegndTrans.Value = 0.3;           // 30% transparency
                            shape.Fill.ShapeShdwOffsetX.Value = 0.1;           // Horizontal offset
                            shape.Fill.ShapeShdwOffsetY.Value = 0.1;           // Vertical offset
                        }
                    }
                }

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