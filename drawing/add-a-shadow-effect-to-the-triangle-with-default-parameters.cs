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

                // Retrieve the triangle shape (assumed to have ID 1)
                Shape shape = page.Shapes.GetShape(1);

                // Apply default shadow effect using cell-based APIs
                shape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple;   // Simple drop shadow
                shape.Fill.ShdwForegnd.Value = "#000000";                    // Black shadow color
                shape.Fill.ShdwForegndTrans.Value = 0.3;                     // 30% transparency

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}