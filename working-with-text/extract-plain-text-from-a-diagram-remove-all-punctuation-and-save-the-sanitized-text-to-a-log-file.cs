using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";
        // Output log file for sanitized text
        string outputPath = "output.txt";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // StringBuilder to collect extracted text
        var textBuilder = new StringBuilder();

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Extract plain text from the shape
                        string shapeText = shape.Text.Value.Text;
                        if (!string.IsNullOrEmpty(shapeText))
                        {
                            textBuilder.AppendLine(shapeText);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        // Combine all extracted text
        string allText = textBuilder.ToString();

        // Remove all punctuation using a regular expression
        string sanitizedText = Regex.Replace(allText, @"[^\w\s]", "");

        try
        {
            // Write the sanitized text to the output log file
            File.WriteAllText(outputPath, sanitizedText);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing log file: {ex.Message}");
        }
    }
}