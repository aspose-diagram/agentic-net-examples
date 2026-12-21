using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file path.
        string inputPath = "input.vsdx";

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

            // Create a memory stream to capture CSV output.
            using (MemoryStream csvStream = new MemoryStream())
            {
                // Save the diagram as CSV into the memory stream.
                diagram.Save(csvStream, SaveFileFormat.Csv);

                // Reset stream position to read from the beginning.
                csvStream.Position = 0;

                // Optionally, read the CSV data as text and display it.
                using (StreamReader reader = new StreamReader(csvStream))
                {
                    string csvContent = reader.ReadToEnd();
                    Console.WriteLine("CSV data captured in memory:");
                    Console.WriteLine(csvContent);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}