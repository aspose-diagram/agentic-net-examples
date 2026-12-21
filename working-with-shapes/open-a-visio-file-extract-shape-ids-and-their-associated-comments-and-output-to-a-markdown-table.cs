using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output markdown file path
        string outputPath = "output.md";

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

            // Open a StreamWriter for the markdown output
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // Write markdown table header
                writer.WriteLine("| Shape ID | Comment |");
                writer.WriteLine("|---|---|");

                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Ensure the page has annotations (comments)
                    if (page.PageSheet?.Annotations == null)
                        continue;

                    // Iterate through each annotation on the page
                    foreach (Annotation ann in page.PageSheet.Annotations)
                    {
                        // Retrieve the associated shape ID (cast to long for consistency)
                        long shapeId = ann.ShapeID;

                        // Retrieve the comment text, handling possible nulls
                        string comment = ann.Comment?.Value ?? string.Empty;

                        // Escape pipe characters in comment to preserve markdown table format
                        comment = comment.Replace("|", "\\|");

                        // Write a row to the markdown table
                        writer.WriteLine($"| {shapeId} | {comment} |");
                    }
                }
            }

            Console.WriteLine($"Comments extracted successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}