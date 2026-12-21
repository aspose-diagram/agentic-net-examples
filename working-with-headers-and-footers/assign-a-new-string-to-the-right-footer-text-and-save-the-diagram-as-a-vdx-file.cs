using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output Visio diagram path (VDX format)
        string outputPath = "output.vdx";

        // Ensure the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Set a new string for the right footer text
                diagram.HeaderFooter.FooterRight = "New footer text";

                // Save the modified diagram as a VDX file
                diagram.Save(outputPath, SaveFileFormat.Vdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}