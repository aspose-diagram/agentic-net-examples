using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Count the number of shapes on the current page
                int shapeCount = page.Shapes.Count;

                // Define base height (in inches) and height increment per shape
                double baseHeight = 11.0;      // example base page height
                double incrementPerShape = 0.5; // additional height per shape

                // Calculate the new page height
                double newHeight = baseHeight + (shapeCount * incrementPerShape);

                // Set the page height using PageProps
                page.PageSheet.PageProps.PageHeight.Value = newHeight;
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}