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
            Diagram diagram = new Diagram(inputPath);

            // Minimum page height in inches
            double minHeight = 5.0;

            // Iterate through all pages and enforce the minimum height
            foreach (Page page in diagram.Pages)
            {
                double currentHeight = page.PageSheet.PageProps.PageHeight.Value;
                if (currentHeight < minHeight)
                {
                    // Set the page height to the minimum value
                    page.PageSheet.PageProps.PageHeight.Value = minHeight;
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}