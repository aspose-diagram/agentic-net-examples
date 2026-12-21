using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output folders.
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify the input folder exists.
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        // Get all VSD files in the input folder.
        string[] vsdFiles = Directory.GetFiles(inputFolder, "*.vsd");

        // Process each file in parallel.
        Parallel.ForEach(vsdFiles, filePath =>
        {
            try
            {
                // Load the Visio diagram.
                Diagram diagram = new Diagram(filePath);

                // Build the output CSV file path.
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
                string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + ".csv");

                // Save the diagram as CSV.
                diagram.Save(outputPath, SaveFileFormat.Csv);
            }
            catch (Exception ex)
            {
                // Report any errors that occur during processing.
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        });
    }
}