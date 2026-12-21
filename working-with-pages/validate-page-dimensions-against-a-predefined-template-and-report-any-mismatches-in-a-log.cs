using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file to validate.
        string inputPath = "input.vsdx";

        // Log file where mismatches will be recorded.
        string logPath = "validation.log";

        // Guard to ensure the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define the template page dimensions (in inches).
        double templateWidth = 8.5;   // Example: US Letter width
        double templateHeight = 11.0; // Example: US Letter height

        try
        {
            // Load the diagram inside a using block as required.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Initialize the log file.
                File.WriteAllText(logPath, $"Page dimension validation report for '{inputPath}'{Environment.NewLine}");

                // Iterate over each page in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve actual page dimensions.
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Compare dimensions with the template (tolerance of 0.001 inches).
                    bool widthMatches = Math.Abs(pageWidth - templateWidth) < 0.001;
                    bool heightMatches = Math.Abs(pageHeight - templateHeight) < 0.001;

                    if (!widthMatches || !heightMatches)
                    {
                        // Build a mismatch description.
                        string message = $"Page ID {page.ID}: " +
                                         $"Width = {pageWidth:F3} in (expected {templateWidth:F3}), " +
                                         $"Height = {pageHeight:F3} in (expected {templateHeight:F3})";

                        // Append the mismatch to the log file.
                        File.AppendAllText(logPath, message + Environment.NewLine);
                    }
                }

                // Indicate completion.
                Console.WriteLine($"Validation completed. See log at: {logPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing.
            Console.Error.WriteLine($"Error during validation: {ex.Message}");
        }
    }
}