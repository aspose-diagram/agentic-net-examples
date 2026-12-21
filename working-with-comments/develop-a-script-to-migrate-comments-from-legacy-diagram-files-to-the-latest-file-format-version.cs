using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input legacy diagram file
        string inputPath = "input.vsd";
        // Output diagram file in the latest format
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the legacy diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through pages and log existing comments
                foreach (Page page in diagram.Pages)
                {
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        string commentText = annotation.Comment?.Value ?? string.Empty;
                        int reviewerId = annotation.ReviewerID?.Value ?? -1;
                        Console.WriteLine($"Page: {page.Name}, ReviewerID: {reviewerId}, Comment: {commentText}");
                    }
                }

                // Save the diagram to the latest VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram successfully saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}