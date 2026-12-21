using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output summary report file path
        string outputReportPath = "outputReport.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // StringBuilder to accumulate plain text from all pages
            StringBuilder reportBuilder = new StringBuilder();

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve the concatenated plain text of the shape
                    string text = shape.Text.Value.Text;

                    // Skip empty or whitespace-only text
                    if (string.IsNullOrWhiteSpace(text))
                        continue;

                    // Remove any HTML tags that might be present
                    string plainText = Regex.Replace(text, "<.*?>", string.Empty);

                    // Append the cleaned text to the report
                    reportBuilder.AppendLine(plainText);
                }

                // Add a separator between pages for readability
                reportBuilder.AppendLine("--- End of Page ---");
            }

            // Write the concatenated text to the summary report file
            File.WriteAllText(outputReportPath, reportBuilder.ToString());
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}