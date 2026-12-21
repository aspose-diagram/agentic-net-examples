using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing VBA project
        string inputPath = "input.vsdx";
        // Output text report summarizing line counts
        string outputReportPath = "report.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load diagram inside a using block as required by the API
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains a VBA project
                if (diagram.VbaProject == null || diagram.VbaProject.Modules == null || diagram.VbaProject.Modules.Count == 0)
                {
                    Console.WriteLine("No VBA modules found in the diagram.");
                    return;
                }

                // Prepare to write the report
                using (StreamWriter writer = new StreamWriter(outputReportPath, false))
                {
                    int totalLines = 0;
                    // Iterate through each VBA module
                    foreach (VbaModule module in diagram.VbaProject.Modules)
                    {
                        // Get the VBA source code
                        string code = module.Codes ?? string.Empty;

                        // Count lines by splitting on newline characters
                        int lineCount = code.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None).Length;

                        // Write module summary
                        string moduleLine = $"Module: {module.Name}, Lines: {lineCount}";
                        Console.WriteLine(moduleLine);
                        writer.WriteLine(moduleLine);

                        totalLines += lineCount;
                    }

                    // Write total summary
                    string totalLine = $"Total lines of code across all modules: {totalLines}";
                    Console.WriteLine(totalLine);
                    writer.WriteLine(totalLine);
                }

                Console.WriteLine($"Report written to {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}