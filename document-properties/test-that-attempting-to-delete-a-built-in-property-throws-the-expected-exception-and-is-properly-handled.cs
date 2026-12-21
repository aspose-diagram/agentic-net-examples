using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Attempt to delete a built‑in property (Title) and handle the expected exception.
            try
            {
                // Built‑in properties are read‑only; assigning null should trigger an exception.
                diagram.DocumentProps.Title = null;
                Console.WriteLine("Built‑in property 'Title' was unexpectedly modified.");
            }
            catch (Exception ex)
            {
                // Expected path: an exception is thrown because built‑in properties cannot be deleted or set to null.
                Console.WriteLine($"Expected exception caught while modifying built‑in property: {ex.Message}");
            }

            // Save the (unchanged) diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Handle any unexpected errors from Aspose.Diagram operations.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}