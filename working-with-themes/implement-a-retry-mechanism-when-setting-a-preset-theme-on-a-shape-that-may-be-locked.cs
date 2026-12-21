using System;
using System.IO;
using System.Threading;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "Themes1.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one page and one shape
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            var page = diagram.Pages[0];
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The first page contains no shapes.");
                return;
            }

            // Retrieve the first shape on the page
            Shape shape = page.Shapes[0];

            // Unlock theme-related protection if it is locked
            if (shape.Protection.LockThemeColors.Value == BOOL.True)
                shape.Protection.LockThemeColors.Value = BOOL.False;
            if (shape.Protection.LockThemeEffects.Value == BOOL.True)
                shape.Protection.LockThemeEffects.Value = BOOL.False;

            // Define retry parameters
            const int maxAttempts = 3;
            int attempt = 0;
            bool success = false;

            // Attempt to set the preset theme with retries
            while (attempt < maxAttempts && !success)
            {
                try
                {
                    // Apply preset theme, variant, and quick style to the shape
                    shape.PresetTheme = PresetThemeValue.Bubble;
                    shape.PresetThemeVariant = PresetThemeVariantValue.Variant3;
                    shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle2;

                    // If no exception, mark as successful
                    success = true;
                }
                catch (Exception ex)
                {
                    attempt++;
                    Console.Error.WriteLine($"Attempt {attempt} failed to set theme: {ex.Message}");
                    if (attempt >= maxAttempts)
                    {
                        // Rethrow after final attempt
                        throw;
                    }
                    // Optional delay before retry
                    Thread.Sleep(100);
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Error processing diagram: {e.Message}");
        }
    }
}