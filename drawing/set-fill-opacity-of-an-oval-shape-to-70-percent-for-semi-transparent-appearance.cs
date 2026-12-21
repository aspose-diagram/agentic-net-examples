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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the first page (index 0)
            Page page = diagram.Pages[0];

            // Retrieve the oval shape by its ID (assumed to be 1)
            Shape ovalShape = page.Shapes.GetShape(1);

            // Ensure the shape uses a solid fill pattern
            ovalShape.Fill.FillPattern.Value = 1;

            // Set fill opacity to 70% (i.e., 30% transparency)
            // Transparency value: 0.0 = opaque, 1.0 = fully transparent
            ovalShape.Fill.FillForegndTrans.Value = 0.30;

            // Optionally set a fill color (e.g., light blue) for visibility
            ovalShape.Fill.FillForegnd.Value = "#ADD8E6";

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}