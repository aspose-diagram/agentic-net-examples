using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for modified diagrams
        string outputFolder = "output";
        // Path for the generated report
        string reportPath = "outputReport.txt";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Prepare to collect report lines
        var reportLines = new System.Collections.Generic.List<string>();
        reportLines.Add("Diagram Header Report");
        reportLines.Add("=====================");
        reportLines.Add(string.Empty);

        // Process each Visio file in the input folder
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");
        foreach (string filePath in diagramFiles)
        {
            try
            {
                // Load the diagram
                Diagram diagram = new Diagram(filePath);

                // Batch modification: set header texts
                diagram.HeaderFooter.HeaderLeft = "Left Header";
                diagram.HeaderFooter.HeaderCenter = "Center Header";
                diagram.HeaderFooter.HeaderRight = "Right Header";

                // Save the modified diagram to the output folder
                string outputPath = Path.Combine(outputFolder, Path.GetFileName(filePath));
                diagram.Save(outputPath, SaveFileFormat.Vsdx);

                // Record the header texts for the report
                string left = diagram.HeaderFooter.HeaderLeft ?? string.Empty;
                string center = diagram.HeaderFooter.HeaderCenter ?? string.Empty;
                string right = diagram.HeaderFooter.HeaderRight ?? string.Empty;

                reportLines.Add($"File: {Path.GetFileName(filePath)}");
                reportLines.Add($"  Header Left   : {left}");
                reportLines.Add($"  Header Center : {center}");
                reportLines.Add($"  Header Right  : {right}");
                reportLines.Add(string.Empty);
            }
            catch (Exception ex)
            {
                // Log any errors that occur during processing of a file
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }

        // Write the report to the specified file
        try
        {
            File.WriteAllLines(reportPath, reportLines);
            Console.WriteLine($"Report generated at: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write report: {ex.Message}");
        }
    }
}