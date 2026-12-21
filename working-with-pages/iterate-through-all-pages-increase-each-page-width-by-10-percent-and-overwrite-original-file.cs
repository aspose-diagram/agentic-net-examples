using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve the current page width (in inches).
                    double currentWidth = page.PageSheet.PageProps.PageWidth.Value;

                    // Increase the width by 10 percent.
                    double newWidth = currentWidth * 1.10;

                    // Apply the new width back to the page.
                    page.PageSheet.PageProps.PageWidth.Value = newWidth;
                }

                // Overwrite the original file with the updated diagram.
                diagram.Save(inputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}