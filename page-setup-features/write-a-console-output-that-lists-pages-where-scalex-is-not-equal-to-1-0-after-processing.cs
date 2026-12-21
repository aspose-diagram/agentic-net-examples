using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages in the diagram
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                // Retrieve the current page
                Page page = diagram.Pages[i];

                // Access the ScaleX value from the page's print properties
                double scaleX = page.PageSheet.PrintProps.ScaleX.Value;

                // List pages where ScaleX is not equal to 1.0
                if (scaleX != 1.0)
                {
                    // Output page index, name (if available), and the ScaleX value
                    string pageName = string.IsNullOrEmpty(page.Name) ? "(no name)" : page.Name;
                    Console.WriteLine($"Page {i} (Name: {pageName}) has ScaleX = {scaleX}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}