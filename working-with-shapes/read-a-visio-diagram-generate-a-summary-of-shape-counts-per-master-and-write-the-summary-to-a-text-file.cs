using System;
using System.IO;
using System.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output summary text file path
        string outputPath = "output.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Dictionary to hold master name and shape count
        var masterCounts = new System.Collections.Generic.Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has an associated master
                    if (shape.Master != null)
                    {
                        string masterName = shape.Master.Name ?? "UnnamedMaster";

                        if (masterCounts.ContainsKey(masterName))
                            masterCounts[masterName]++;
                        else
                            masterCounts[masterName] = 1;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        try
        {
            // Write the summary to the output text file
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                writer.WriteLine("Shape count per master:");
                foreach (var kvp in masterCounts.OrderBy(k => k.Key))
                {
                    writer.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing summary file: {ex.Message}");
        }
    }
}