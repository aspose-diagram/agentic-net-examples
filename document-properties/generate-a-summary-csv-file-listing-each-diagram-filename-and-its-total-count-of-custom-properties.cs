using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio diagram files
        string inputFolder = "input";
        // Output CSV file path
        string outputPath = "summary.csv";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Prepare a list to hold CSV lines
        var csvLines = new System.Collections.Generic.List<string>();
        // Add CSV header
        csvLines.Add("Filename,CustomPropertyCount");

        // Gather Visio files with common extensions
        string[] vsdxFiles = Directory.GetFiles(inputFolder, "*.vsdx");
        string[] vsdFiles = Directory.GetFiles(inputFolder, "*.vsd");
        string[] allFiles = new string[vsdxFiles.Length + vsdFiles.Length];
        vsdxFiles.CopyTo(allFiles, 0);
        vsdFiles.CopyTo(allFiles, vsdxFiles.Length);

        // Process each diagram file
        foreach (string filePath in allFiles)
        {
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Count custom document properties
                    int customPropCount = diagram.DocumentProps.CustomProps.Count;

                    // Add a CSV line with the filename and count
                    string line = $"{Path.GetFileName(filePath)},{customPropCount}";
                    csvLines.Add(line);
                }
            }
            catch (Exception ex)
            {
                // Log any errors and continue with the next file
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }

        try
        {
            // Write all CSV lines to the output file
            File.WriteAllLines(outputPath, csvLines);
            Console.WriteLine($"Summary CSV created at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write CSV file: {ex.Message}");
        }
    }
}