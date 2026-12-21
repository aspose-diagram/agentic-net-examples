using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output diagnostic report
        string outputReportPath = "outputReport.txt";

        // Verify the input file exists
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
                // Prepare the report writer
                using (StreamWriter writer = new StreamWriter(outputReportPath))
                {
                    // Build a string with all page identifiers for reference
                    string allPagesInfo = "";
                    foreach (Page page in diagram.Pages)
                    {
                        // Page ID and Name
                        allPagesInfo += $"[ID={page.ID}, Name={page.Name}] ";
                    }

                    // Iterate through each window in the diagram
                    foreach (Window window in diagram.Windows)
                    {
                        // Retrieve visibility settings as textual values
                        string showGrid = window.ShowGrid == BOOL.True ? "True" : "False";
                        string showGuides = window.ShowGuides == BOOL.True ? "True" : "False";
                        string showRulers = window.ShowRulers == BOOL.True ? "True" : "False";
                        string showPageBreaks = window.ShowPageBreaks == BOOL.True ? "True" : "False";

                        // Since Window does not expose a direct Page association, assume it applies to all pages
                        string appliesTo = string.IsNullOrWhiteSpace(allPagesInfo) ? "None" : allPagesInfo.Trim();

                        // Write diagnostic line for the current window
                        writer.WriteLine($"Window ID={window.ID}: ShowGrid={showGrid}, ShowGuides={showGuides}, ShowRulers={showRulers}, ShowPageBreaks={showPageBreaks}, AppliesTo={appliesTo}");
                    }
                }

                Console.WriteLine($"Diagnostic report generated at {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}