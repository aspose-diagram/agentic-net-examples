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

            // Determine the maximum number of shapes on any page
            int maxShapeCount = 0;
            foreach (Page page in diagram.Pages)
            {
                int shapeCount = page.Shapes.Count;
                if (shapeCount > maxShapeCount)
                    maxShapeCount = shapeCount;
            }

            // Base footer margin in inches
            double baseMargin = 0.5;
            // Additional margin: 0.1 inch for each 10 shapes (rounded up)
            double extraMargin = Math.Ceiling(maxShapeCount / 10.0) * 0.1;
            double newFooterMargin = baseMargin + extraMargin;

            // Apply the calculated footer margin to the document
            diagram.HeaderFooter.FooterMargin.Value = newFooterMargin;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}