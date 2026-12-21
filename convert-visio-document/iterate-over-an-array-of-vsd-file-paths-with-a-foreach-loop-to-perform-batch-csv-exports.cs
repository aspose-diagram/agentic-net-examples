using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the list of Visio files to be exported to CSV.
        string[] inputPaths = new string[]
        {
            "diagram1.vsd",
            "diagram2.vsd",
            "diagram3.vsd"
        };

        // Iterate over each file path.
        foreach (string inputPath in inputPaths)
        {
            // Verify that the input file exists.
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"Input file does not exist: {inputPath}");
                continue;
            }

            // Determine the output CSV file path (same folder, .csv extension).
            string outputPath = Path.ChangeExtension(inputPath, ".csv");

            try
            {
                // Load the Visio diagram inside a using block.
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Export the diagram to CSV format.
                    diagram.Save(outputPath, SaveFileFormat.Csv);
                    Console.WriteLine($"Exported '{inputPath}' to CSV as '{outputPath}'.");
                }
            }
            catch (Exception ex)
            {
                // Write any errors that occur during processing.
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}