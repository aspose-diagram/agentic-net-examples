using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram using the constructor inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve and display the total number of pages
                int pageCount = diagram.Pages.Count;
                Console.WriteLine($"Diagram loaded successfully. Page count: {pageCount}");

                // Iterate through each page to ensure they are accessible
                foreach (Page page in diagram.Pages)
                {
                    // Display page ID and name (if available)
                    string pageName = page.NameU ?? "(no name)";
                    Console.WriteLine($"Page ID: {page.ID}, Name: {pageName}");
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during loading or processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}