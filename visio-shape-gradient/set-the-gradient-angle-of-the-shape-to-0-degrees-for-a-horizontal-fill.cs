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

            // Ensure there is at least one page and one shape
            if (diagram.Pages.Count == 0 || diagram.Pages[0].Shapes.Count == 0)
            {
                Console.Error.WriteLine("Diagram does not contain any pages or shapes.");
                return;
            }

            // Retrieve the first shape on the first page
            Shape shape = diagram.Pages[0].Shapes[0];

            // Enable gradient fill by setting the fill pattern to gradient (value 25)
            shape.Fill.FillPattern.Value = 25;

            // Turn on the gradient fill
            shape.Fill.GradientFill.GradientEnabled.Value = BOOL.True;

            // Set the gradient angle to 0 degrees for a horizontal fill
            shape.Fill.GradientFill.GradientAngle.Value = 0;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}