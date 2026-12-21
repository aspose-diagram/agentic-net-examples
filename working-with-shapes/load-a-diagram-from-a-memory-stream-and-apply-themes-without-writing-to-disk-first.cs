using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path (loaded into memory)
        string inputPath = "input.vsdx";
        // Output Visio file path after applying theme
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Read the input file into a memory stream
            byte[] fileBytes = File.ReadAllBytes(inputPath);
            using (MemoryStream ms = new MemoryStream(fileBytes))
            {
                // Load diagram directly from the memory stream
                using (Diagram diagram = new Diagram(ms))
                {
                    // Apply a preset theme to each page in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        // Set the preset theme (e.g., Bubble)
                        page.PresetTheme = PresetThemeValue.Bubble;
                        // Optionally set a variant for the theme
                        page.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                    }

                    // Save the modified diagram to the output file
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }

            Console.WriteLine("Diagram loaded from memory, theme applied, and saved successfully.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}