using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VSDX files
        string inputFolder = "input";

        // Output CSV report path
        string outputReportPath = "report.csv";

        // Verify that the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Collect all VSDX files in the input folder
        string[] vsdxFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Prepare a list to hold file name and page count pairs
        List<(string FileName, int PageCount)> results = new List<(string, int)>();

        // Iterate over each VSDX file and extract page count
        foreach (string filePath in vsdxFiles)
        {
            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(filePath);

                // Retrieve the number of pages
                int pageCount = diagram.Pages.Count;

                // Store the result (use only the file name, not full path)
                string fileName = Path.GetFileName(filePath);
                results.Add((fileName, pageCount));
            }
            catch (Exception ex)
            {
                // Log any errors encountered while processing a file
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }

        // Write the results to the CSV report
        try
        {
            using (StreamWriter writer = new StreamWriter(outputReportPath))
            {
                // Write CSV header
                writer.WriteLine("FileName,PageCount");

                // Write each result line
                foreach (var entry in results)
                {
                    writer.WriteLine($"{entry.FileName},{entry.PageCount}");
                }
            }

            Console.WriteLine($"Report generated successfully at: {outputReportPath}");
        }
        catch (Exception ex)
        {
            // Log any errors encountered while writing the CSV
            Console.Error.WriteLine($"Error writing report file '{outputReportPath}': {ex.Message}");
        }
    }
}