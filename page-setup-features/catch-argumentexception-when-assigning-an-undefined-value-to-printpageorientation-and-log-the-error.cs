using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Access the first page of the diagram
            Page page = diagram.Pages[0];

            try
            {
                // Attempt to assign an undefined orientation value (invalid enum)
                page.PageSheet.PrintProps.PrintPageOrientation.Value = (PrintPageOrientationValue)999;
            }
            catch (ArgumentException ex)
            {
                // Log the ArgumentException that occurs due to invalid enum value
                Console.Error.WriteLine($"ArgumentException caught while setting PrintPageOrientation: {ex.Message}");
            }

            // Save the diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Log any unexpected errors that may occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}