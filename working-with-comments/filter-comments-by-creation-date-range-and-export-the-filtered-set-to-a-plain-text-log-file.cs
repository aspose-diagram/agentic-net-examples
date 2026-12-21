using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output plain‑text log file
        string outputPath = "output.txt";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define the date range for filtering comments
        DateTime startDate = new DateTime(2023, 1, 1);
        DateTime endDate = new DateTime(2023, 12, 31);

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare the output file
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    // Iterate through all pages in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        // Access annotations (comments) on the current page
                        foreach (Annotation annotation in page.PageSheet.Annotations)
                        {
                            // Ensure the annotation has a creation date
                            if (annotation.Date != null)
                            {
                                DateTime creationDate = annotation.Date.Value;
                                // Check if the creation date falls within the specified range
                                if (creationDate >= startDate && creationDate <= endDate)
                                {
                                    // Retrieve comment text safely
                                    string commentText = annotation.Comment?.Value ?? string.Empty;
                                    // Write a line to the log file: Page name, Shape ID, Date, Comment
                                    writer.WriteLine($"Page: {page.NameU}, ShapeID: {annotation.ShapeID}, Date: {creationDate:yyyy-MM-dd}, Comment: {commentText}");
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}