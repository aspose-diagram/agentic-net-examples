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

        // Load the Visio diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the Pages collection
                int pageCount = diagram.Pages.Count;
                Console.WriteLine($"Total pages: {pageCount}");

                // Iterate over each page and display its ID and Name
                for (int i = 0; i < pageCount; i++)
                {
                    Page page = diagram.Pages[i];
                    Console.WriteLine($"Page {i + 1}: ID = {page.ID}, Name = {page.Name}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}