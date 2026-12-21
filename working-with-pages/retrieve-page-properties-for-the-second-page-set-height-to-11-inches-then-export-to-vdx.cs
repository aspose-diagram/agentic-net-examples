using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least two pages.
            if (diagram.Pages.Count < 2)
            {
                Console.Error.WriteLine("The diagram does not contain a second page.");
                return;
            }

            // Retrieve the second page (index 1).
            Page page = diagram.Pages[1];

            // Output current page dimensions.
            double currentWidth = page.PageSheet.PageProps.PageWidth.Value;
            double currentHeight = page.PageSheet.PageProps.PageHeight.Value;
            Console.WriteLine($"Original page size - Width: {currentWidth} inches, Height: {currentHeight} inches");

            // Set the page height to 11 inches.
            page.PageSheet.PageProps.PageHeight.Value = 11.0;
            Console.WriteLine("Page height set to 11 inches.");

            // Save the modified diagram to VDX format.
            diagram.Save(outputPath, SaveFileFormat.Vdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}