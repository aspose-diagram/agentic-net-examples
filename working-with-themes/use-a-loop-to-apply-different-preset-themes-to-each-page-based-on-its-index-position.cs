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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Loop through each page and apply a preset theme based on its index
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                // Retrieve the page by index
                Page page = diagram.Pages[i];

                // Apply a preset theme (using the only confirmed theme value)
                page.PresetTheme = PresetThemeValue.Bubble;

                // Apply a variant to differentiate pages
                // Cycle through three variants (Variant1, Variant2, Variant3) if they exist
                switch (i % 3)
                {
                    case 0:
                        page.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                        break;
                    case 1:
                        page.PresetThemeVariant = PresetThemeVariantValue.Variant2;
                        break;
                    case 2:
                        page.PresetThemeVariant = PresetThemeVariantValue.Variant3;
                        break;
                }
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}