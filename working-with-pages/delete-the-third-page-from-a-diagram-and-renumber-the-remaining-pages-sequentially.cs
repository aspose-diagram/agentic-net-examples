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

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Delete the third page (index 2) if it exists
                if (diagram.Pages.Count >= 3)
                {
                    Page pageToRemove = diagram.Pages[2];
                    diagram.Pages.Remove(pageToRemove);
                }

                // Renumber remaining pages sequentially starting from 1
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    Page page = diagram.Pages[i];
                    page.ID = i + 1;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}