using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Apply a preset theme to each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Example theme: Bubble with Variant1
                    page.PresetTheme = PresetThemeValue.Bubble;
                    page.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                }

                // Save the themed diagram to a memory stream (no disk I/O)
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    diagram.Save(memoryStream, SaveFileFormat.Vsdx);

                    // Reset stream position for downstream processing
                    memoryStream.Position = 0;

                    // Example output: report the size of the saved stream
                    Console.WriteLine($"Diagram saved to memory stream. Size: {memoryStream.Length} bytes.");
                    // Further processing of memoryStream can be performed here
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}