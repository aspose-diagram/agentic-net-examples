using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VSD files
        string inputFolder = "input";
        // Output folder for generated CSV files
        string outputFolder = "output";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all VSD files in the input folder
        string[] vsdFiles = Directory.GetFiles(inputFolder, "*.vsd");

        foreach (string vsdPath in vsdFiles)
        {
            // Determine the CSV output file path
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(vsdPath);
            string csvPath = Path.Combine(outputFolder, fileNameWithoutExt + ".csv");

            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(vsdPath);

                // Save the diagram as CSV
                diagram.Save(csvPath, SaveFileFormat.Csv);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{vsdPath}': {ex.Message}");
            }
        }
    }
}