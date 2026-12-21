using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file and output CSV file paths.
        string inputPath = "input.vsd";
        string outputPath = "output.csv";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Create a FileStream for the CSV output inside a using block.
            using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                // Save the diagram as CSV to the stream.
                diagram.Save(fs, SaveFileFormat.Csv);
            }

            Console.WriteLine($"Diagram successfully converted to CSV: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}