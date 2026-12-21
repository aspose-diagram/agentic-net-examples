using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";
        // Output CSV file for page information
        string outputPath = "pages.csv";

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

            // Open a StreamWriter to create the CSV file
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // Write CSV header
                writer.WriteLine("PageID,PageName");

                // Enumerate each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page ID and name
                    long pageId = page.ID;
                    string pageName = page.Name;

                    // Write the page information as a CSV line
                    writer.WriteLine($"{pageId},{pageName}");
                }
            }

            Console.WriteLine($"Page information written to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}