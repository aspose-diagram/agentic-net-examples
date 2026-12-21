using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Record the start time before saving.
                DateTime startTime = DateTime.Now;

                // Save the diagram to PDF format.
                diagram.Save(outputPath, SaveFileFormat.Pdf);

                // Record the end time after saving.
                DateTime endTime = DateTime.Now;

                // Calculate and log the total conversion duration.
                TimeSpan duration = endTime - startTime;
                Console.WriteLine($"Conversion time: {duration.TotalMilliseconds} ms");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during loading or saving.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}