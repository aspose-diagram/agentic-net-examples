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

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least three pages
                if (diagram.Pages.Count < 3)
                {
                    Console.Error.WriteLine("The diagram does not contain at least three pages.");
                    return;
                }

                // Retrieve the third page (index 2)
                Page thirdPage = diagram.Pages[2];

                // Move the third page to the first position (index 0)
                thirdPage.MoveTo(0);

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