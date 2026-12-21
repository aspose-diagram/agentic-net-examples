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
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Determine if the shape has a missing fill color
                        bool missingFill = string.IsNullOrEmpty(shape.Fill.FillForegnd.Value) ||
                                           shape.Fill.FillPattern.Value == 0;

                        if (missingFill)
                        {
                            // Assign a solid fill pattern
                            shape.Fill.FillPattern.Value = 1; // Solid fill

                            // Set a default fill color (red)
                            shape.Fill.FillForegnd.Value = "#FF0000";

                            // Ensure the fill is fully opaque
                            shape.Fill.FillForegndTrans.Value = 0.0;
                        }
                    }
                }

                // Save the corrected diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}