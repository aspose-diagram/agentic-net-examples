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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least three pages (zero‑based index 2)
            if (diagram.Pages.Count <= 2)
            {
                Console.Error.WriteLine("The diagram does not contain a third page to delete.");
                // Save the original diagram unchanged
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                return;
            }

            // Retrieve the third page (index 2)
            Page pageToDelete = diagram.Pages[2];

            // Check if the page contains any shapes
            if (pageToDelete.Shapes.Count == 0)
            {
                // Create a new diagram that will contain all pages except the third one
                Diagram newDiagram = new Diagram();

                // Copy masters from the source diagram
                foreach (Master master in diagram.Masters)
                {
                    newDiagram.Masters.Add(master);
                }

                // Copy pages except the third page
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    if (i == 2)
                        continue; // Skip the page we want to delete

                    Page srcPage = diagram.Pages[i];
                    Page newPage = new Page();
                    newPage.Copy(srcPage);
                    newDiagram.Pages.Add(newPage);
                }

                // Save the resulting diagram without the third page
                newDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Third page was empty and has been removed.");
            }
            else
            {
                // Page contains shapes; do not delete to preserve data integrity
                Console.WriteLine("Third page contains shapes and will not be deleted.");
                // Save the original diagram unchanged
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}