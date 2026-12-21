using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file located on a network share.
        string inputPath = @"\\networkshare\folder\input.vsd";

        // Define the output CSV file path.
        string outputPath = "output.csv";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the specified file.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Save the diagram content as CSV.
                diagram.Save(outputPath, SaveFileFormat.Csv);
            }

            Console.WriteLine($"Diagram successfully saved as CSV to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during loading or saving.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}