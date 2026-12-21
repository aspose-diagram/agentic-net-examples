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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve the document title (built‑in property)
                string title = diagram.DocumentProps.Title;

                // Set the header text to the document title (centered)
                diagram.HeaderFooter.HeaderCenter = title;

                // Configure the header/footer font: Arial, 12 pt
                var headerFont = diagram.HeaderFooter.HeaderFooterFont;
                headerFont.FaceName = "Arial";
                // Height uses a negative mapping: DesiredPt * -1.333 ≈ -16 for 12 pt
                headerFont.Height = -16;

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