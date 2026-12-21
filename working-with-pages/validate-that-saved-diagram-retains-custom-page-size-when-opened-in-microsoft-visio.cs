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

        // Desired custom page size (in inches)
        double customWidth = 11.0;
        double customHeight = 8.5;

        // Load diagram, set custom page size, and save
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page
                Page page = diagram.Pages[0];

                // Set custom width and height
                page.PageSheet.PageProps.PageWidth.Value = customWidth;
                page.PageSheet.PageProps.PageHeight.Value = customHeight;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during modify/save: {ex.Message}");
            return;
        }

        // Reload the saved diagram and verify the page size
        try
        {
            using (Diagram savedDiagram = new Diagram(outputPath))
            {
                Page savedPage = savedDiagram.Pages[0];
                double savedWidth = savedPage.PageSheet.PageProps.PageWidth.Value;
                double savedHeight = savedPage.PageSheet.PageProps.PageHeight.Value;

                const double tolerance = 0.001;
                bool widthMatches = Math.Abs(savedWidth - customWidth) <= tolerance;
                bool heightMatches = Math.Abs(savedHeight - customHeight) <= tolerance;

                if (!widthMatches || !heightMatches)
                {
                    throw new Exception($"Page size mismatch. Expected {customWidth}x{customHeight}, got {savedWidth}x{savedHeight}");
                }

                Console.WriteLine("Custom page size retained after saving.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during verification: {ex.Message}");
        }
    }
}