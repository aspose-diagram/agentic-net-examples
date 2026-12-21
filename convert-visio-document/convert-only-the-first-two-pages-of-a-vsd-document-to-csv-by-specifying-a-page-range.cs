using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (VSD/VSDX)
        string inputPath = "input.vsdx";
        // Output CSV file containing data from the first two pages
        string outputPath = "output.csv";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram
            Diagram sourceDiagram = new Diagram(inputPath);

            // Create a new empty diagram to hold only the required pages
            Diagram targetDiagram = new Diagram();

            // Copy all masters from the source diagram (required for page content)
            foreach (Master master in sourceDiagram.Masters)
            {
                targetDiagram.Masters.Add(master);
            }

            // Determine how many pages to copy (up to two)
            int pagesToCopy = Math.Min(2, sourceDiagram.Pages.Count);

            // Copy the first two pages into the new diagram
            for (int i = 0; i < pagesToCopy; i++)
            {
                Page sourcePage = sourceDiagram.Pages[i];
                Page newPage = new Page();
                newPage.Copy(sourcePage);
                targetDiagram.Pages.Add(newPage);
            }

            // If the target diagram contains an initial empty page, remove it
            if (targetDiagram.Pages.Count > pagesToCopy)
            {
                // The first page added by the default constructor is usually empty
                targetDiagram.Pages.Remove(targetDiagram.Pages[0]);
            }

            // Save the new diagram as CSV (contains data from the first two pages)
            targetDiagram.Save(outputPath, SaveFileFormat.Csv);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}