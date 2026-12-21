using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file after orientation updates
        string outputPath = "output.vsdx";
        // Backup file path
        string backupPath = "backup.vsdx";
        if (!System.IO.File.Exists(backupPath))
        {
            Console.Error.WriteLine($"File not found: {backupPath}");
            return;
        }

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (ensures proper disposal)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // TODO: If a Diagram.Clone method becomes available, use it here to create a deep copy.
                // Currently, save a backup copy of the original diagram.
                diagram.Save(backupPath, SaveFileFormat.Vsdx);

                // Apply bulk orientation update: set all pages to Landscape
                foreach (Page page in diagram.Pages)
                {
                    // Set page orientation to Landscape
                    page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
                }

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