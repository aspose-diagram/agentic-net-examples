using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there are at least two pages to reorder
                if (diagram.Pages.Count < 2)
                {
                    Console.Error.WriteLine("Diagram does not contain enough pages to reorder.");
                    return;
                }

                // Get the last page (zero‑based index)
                Page lastPage = diagram.Pages[diagram.Pages.Count - 1];

                // Move the last page to the second position (index 1)
                lastPage.MoveTo(1);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}