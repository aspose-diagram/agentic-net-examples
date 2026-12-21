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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the header/footer font settings
            HeaderFooterFont headerFont = diagram.HeaderFooter.HeaderFooterFont;

            // Preserve existing font name and size
            string existingFaceName = headerFont.FaceName;
            int existingHeight = headerFont.Height;

            // Apply bold weight (700) and underline
            headerFont.FaceName = existingFaceName; // keep original font name
            headerFont.Height = existingHeight;     // keep original size
            headerFont.Weight = 700;                // 700 = bold
            headerFont.Underline = BOOL.True;       // enable underline

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}