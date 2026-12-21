using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Output report file path
        string outputReportPath = "outputReport.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Dictionary to hold master name and its usage count
                Dictionary<string, int> masterUsage = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Ensure the shape has an associated master
                        if (shape.Master != null)
                        {
                            string masterName = shape.Master.Name ?? "UnnamedMaster";

                            // Increment count for this master
                            if (masterUsage.ContainsKey(masterName))
                                masterUsage[masterName]++;
                            else
                                masterUsage[masterName] = 1;
                        }
                    }
                }

                // Prepare report lines
                List<string> reportLines = new List<string>();
                reportLines.Add("Master Usage Report");
                reportLines.Add("====================");
                foreach (var kvp in masterUsage)
                {
                    reportLines.Add($"Master Name: {kvp.Key}, Usage Count: {kvp.Value}");
                }

                // Write report to console
                foreach (string line in reportLines)
                {
                    Console.WriteLine(line);
                }

                // Write report to file
                File.WriteAllLines(outputReportPath, reportLines);
                Console.WriteLine($"Report saved to: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}