using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing diagram files
        string inputFolder = "input";
        // Output report file path
        string outputReportPath = "outputReport.txt";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Prepare the report file
        try
        {
            using (StreamWriter reportWriter = new StreamWriter(outputReportPath))
            {
                // Write header
                reportWriter.WriteLine("Diagram File,Custom Property Count");

                // Enumerate supported diagram files in the input folder
                string[] supportedExtensions = new[] { ".vsdx", ".vsd", ".vssx", ".vss", ".vstx", ".vst", ".vdx" };
                string[] diagramFiles = Directory.GetFiles(inputFolder);

                foreach (string filePath in diagramFiles)
                {
                    // Process only files with supported extensions
                    string ext = Path.GetExtension(filePath);
                    if (Array.IndexOf(supportedExtensions, ext.ToLowerInvariant()) < 0)
                        continue;

                    try
                    {
                        // Load diagram inside a using block
                        using (Diagram diagram = new Diagram(filePath))
                        {
                            // Count document-level custom properties
                            int customPropCount = diagram.DocumentProps?.CustomProps?.Count ?? 0;

                            // Prepare report line
                            string fileName = Path.GetFileName(filePath);
                            string line = $"{fileName},{customPropCount}";

                            // Write to console and report file
                            Console.WriteLine(line);
                            reportWriter.WriteLine(line);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log loading or processing errors
                        Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
                    }
                }
            }

            Console.WriteLine($"Report generated at: {outputReportPath}");
        }
        catch (Exception ex)
        {
            // Log errors related to report file creation/writing
            Console.Error.WriteLine($"Failed to create or write the report: {ex.Message}");
        }
    }
}