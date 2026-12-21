using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        string outputPath = "output.vsdx";

        // Verify that input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the primary diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Load the diagram to be merged
                using (Diagram other = new Diagram(secondPath))
                {
                    // Merge all pages and masters from the second diagram into the first
                    diagram.Combine(other);
                }

                // Rename pages sequentially to avoid naming conflicts
                int pageIndex = 1;
                foreach (Page page in diagram.Pages)
                {
                    page.Name = $"Page{pageIndex}";
                    pageIndex++;
                }

                // Save the merged diagram with renamed pages
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
            return;
        }
    }
}