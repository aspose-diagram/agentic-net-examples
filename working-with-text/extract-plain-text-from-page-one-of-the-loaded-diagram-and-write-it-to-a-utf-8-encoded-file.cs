using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (page one will be processed)
        string inputPath = "input.vsdx";
        // Output text file (UTF-8 encoded)
        string outputPath = "output.txt";

        // Verify that the input file exists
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
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Retrieve the first page (index 0)
                Page page = diagram.Pages[0];

                // StringBuilder to accumulate extracted text
                StringBuilder sb = new StringBuilder();

                // Iterate over all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Guard against null Text objects
                    if (shape.Text == null || shape.Text.Value == null)
                        continue;

                    // Get the plain text of the shape
                    string rawText = shape.Text.Value.Text;

                    // Skip empty strings
                    if (string.IsNullOrEmpty(rawText))
                        continue;

                    // Remove any HTML tags that might be present
                    string cleanText = Regex.Replace(rawText, "<.*?>", string.Empty);

                    // Append the cleaned text to the result
                    sb.AppendLine(cleanText);
                }

                // Write the accumulated text to the output file using UTF-8 encoding
                File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}