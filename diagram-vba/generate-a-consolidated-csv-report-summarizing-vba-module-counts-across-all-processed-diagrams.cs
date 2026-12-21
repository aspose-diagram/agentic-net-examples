using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Vba;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio diagrams
        string inputFolder = "input";
        // Output CSV report path
        string outputReportPath = "outputReport.csv";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Prepare CSV lines with header
        List<string> csvLines = new List<string>();
        csvLines.Add("DiagramFile,ModuleCount");

        // Get all Visio files in the input folder (common extensions)
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");
        // Include other possible Visio extensions if needed
        // string[] otherFiles = Directory.GetFiles(inputFolder, "*.vsd");
        // diagramFiles = diagramFiles.Concat(otherFiles).ToArray();

        foreach (string diagramPath in diagramFiles)
        {
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(diagramPath))
                {
                    int moduleCount = 0;

                    // Access VBA modules collection if present
                    if (diagram.VbaProject != null && diagram.VbaProject.Modules != null)
                    {
                        // Count modules by iterating (safe if Count property is unavailable)
                        foreach (VbaModule module in diagram.VbaProject.Modules)
                        {
                            moduleCount++;
                        }
                    }

                    // Add CSV line for this diagram
                    string fileName = Path.GetFileName(diagramPath);
                    csvLines.Add($"{fileName},{moduleCount}");
                }
            }
            catch (Exception ex)
            {
                // Log any errors but continue processing other files
                Console.Error.WriteLine($"Error processing '{diagramPath}': {ex.Message}");
            }
        }

        // Write the CSV report to the output file
        try
        {
            File.WriteAllLines(outputReportPath, csvLines);
            Console.WriteLine($"CSV report generated at: {outputReportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write CSV report: {ex.Message}");
        }
    }
}