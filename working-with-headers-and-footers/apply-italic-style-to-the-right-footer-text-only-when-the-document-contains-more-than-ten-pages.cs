using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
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

            // Check if the document has more than ten pages
            if (diagram.Pages.Count > 10)
            {
                // Apply italic style to the footer font (affects all footer text)
                diagram.HeaderFooter.HeaderFooterFont.Italic = BOOL.True;

                // Optionally set or modify the right footer text
                // Here we keep the existing text; you can assign a new string if needed
                // diagram.HeaderFooter.FooterRight = diagram.HeaderFooter.FooterRight;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}