using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output Visio diagram path
        string outputPath = "output.vsdx";
        // Runtime parameter: true to enable protection, false to disable
        bool enableProtection = true;

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Toggle document-level protection based on the runtime flag
                if (enableProtection)
                {
                    diagram.DocumentSettings.ProtectBkgnds = BOOL.True;
                    diagram.DocumentSettings.ProtectMasters = BOOL.True;
                    diagram.DocumentSettings.ProtectShapes = BOOL.True;
                    diagram.DocumentSettings.ProtectStyles = BOOL.True;
                }
                else
                {
                    diagram.DocumentSettings.ProtectBkgnds = BOOL.False;
                    diagram.DocumentSettings.ProtectMasters = BOOL.False;
                    diagram.DocumentSettings.ProtectShapes = BOOL.False;
                    diagram.DocumentSettings.ProtectStyles = BOOL.False;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath} with protection {(enableProtection ? "enabled" : "disabled")}.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}