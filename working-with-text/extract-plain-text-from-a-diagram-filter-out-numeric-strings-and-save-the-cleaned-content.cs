using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output text file path
        string outputPath = "output.txt";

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
                // Collect non‑numeric text fragments
                List<string> cleanedTexts = new List<string>();

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Get the plain text of the shape
                        string text = shape.Text.Value.Text;

                        // Skip empty or whitespace-only text
                        if (string.IsNullOrWhiteSpace(text))
                            continue;

                        // Trim the text for accurate numeric check
                        string trimmed = text.Trim();

                        // Filter out numeric strings (whole string parses as a number)
                        if (double.TryParse(trimmed, out _))
                            continue;

                        // Add the cleaned text to the list
                        cleanedTexts.Add(trimmed);
                    }
                }

                // Combine all cleaned texts into a single string separated by new lines
                string result = string.Join(Environment.NewLine, cleanedTexts);

                // Write the result to the output file
                File.WriteAllText(outputPath, result);
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}