using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Guard to ensure the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Keyword to search for in the event cell
        string keyword = "Important";

        // Compile a case‑insensitive regular expression for the keyword
        Regex regex = new Regex(Regex.Escape(keyword), RegexOptions.IgnoreCase);

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // NOTE: The EventComment cell does not exist in Aspose.Diagram.
                    // As a substitute, we use the TheText event cell which is available.
                    // This demonstrates how to apply a regex filter to an event cell.

                    string formula = shape.Event.TheText.Ufe.F;

                    if (formula != null && regex.IsMatch(formula))
                    {
                        // Shape matches the keyword in the event formula
                        Console.WriteLine($"Shape ID {shape.ID} on page {page.ID} matches the keyword.");
                    }
                }
            }

            // Optionally, save the diagram unchanged (demonstration of saving)
            string outputPath = "output.vsdx";
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}