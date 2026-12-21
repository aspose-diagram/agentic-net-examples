using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all annotations (comments) on the page
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        // Retrieve the comment text; handle possible nulls
                        string commentText = annotation.Comment?.Value ?? string.Empty;

                        // Check for empty or whitespace-only comments
                        if (string.IsNullOrWhiteSpace(commentText))
                        {
                            // Report a warning for the offending comment
                            Console.WriteLine($"Warning: Empty comment found on page {page.Name} (MarkerIndex: {annotation.MarkerIndex?.Value})");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}