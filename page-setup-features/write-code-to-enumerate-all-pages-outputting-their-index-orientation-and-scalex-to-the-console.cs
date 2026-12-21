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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                int pageIndex = 0;

                // Iterate through all pages in the diagram
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Retrieve orientation from PrintProps
                    var orientationValue = page.PageSheet.PrintProps.PrintPageOrientation.Value;
                    string orientation = orientationValue.ToString();

                    // Retrieve ScaleX from PrintProps
                    double scaleX = page.PageSheet.PrintProps.ScaleX.Value;

                    // Output page information to the console
                    Console.WriteLine($"Page Index: {pageIndex}, Orientation: {orientation}, ScaleX: {scaleX}");

                    pageIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}