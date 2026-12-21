using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (VDX format)
        string inputPath = "input.vdx";

        // Verify that the input file exists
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
                // Retrieve the number of pages in the diagram
                int pageCount = diagram.Pages.Count;

                // Output the page count
                Console.WriteLine($"Page count: {pageCount}");

                // Simple validation: ensure there is at least one page
                if (pageCount == 0)
                {
                    throw new Exception("The diagram contains no pages.");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}