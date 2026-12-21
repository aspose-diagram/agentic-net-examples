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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Set default font for rendering (optional but ensures Arial is available)
            FontConfigs.DefaultFontName = "Arial";

            // Configure header font: Arial, 10 pt (converted to internal height), bold
            HeaderFooterFont headerFont = diagram.HeaderFooter.HeaderFooterFont;
            headerFont.FaceName = "Arial";
            // Convert 10 pt to internal height using the required formula (10 * -1.333 ≈ -13)
            headerFont.Height = -13;
            // Bold weight (700)
            headerFont.Weight = 700;

            // Set left header text (example text)
            diagram.HeaderFooter.HeaderLeft = "Left Header Text";

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}