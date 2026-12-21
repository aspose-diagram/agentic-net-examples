using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path after modification
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Access the header/footer font object
            HeaderFooterFont headerFont = diagram.HeaderFooter.HeaderFooterFont;

            // Display current header font properties
            Console.WriteLine("Current Header Font Settings:");
            Console.WriteLine($"FaceName: {headerFont.FaceName}");
            Console.WriteLine($"Height: {headerFont.Height}");
            Console.WriteLine($"Weight: {headerFont.Weight}");
            Console.WriteLine($"Italic: {headerFont.Italic}");
            Console.WriteLine($"Underline: {headerFont.Underline}");
            Console.WriteLine($"StrikeOut: {headerFont.StrikeOut}");

            // Change the font style to italic
            headerFont.Italic = BOOL.True;

            // Verify that the change was applied
            if (headerFont.Italic != BOOL.True)
            {
                throw new Exception("Failed to set header font to italic.");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);

            // Reload the saved diagram to confirm persistence (optional)
            Diagram savedDiagram = new Diagram(outputPath);
            BOOL isItalic = savedDiagram.HeaderFooter.HeaderFooterFont.Italic;

            // Output verification result
            if (isItalic == BOOL.True)
            {
                Console.WriteLine("Header font successfully set to italic and verified.");
            }
            else
            {
                throw new Exception("Verification failed: Header font is not italic after saving.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}