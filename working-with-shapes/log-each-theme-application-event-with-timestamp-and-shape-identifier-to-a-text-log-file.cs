using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing shapes to which the theme will be applied
        string inputPath = "Themes1.vsdx";
        // Output Visio file after theme application
        string outputPath = "output.vsdx";
        // Log file to record each theme application event
        string logPath = "theme_log.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Open a StreamWriter for logging; append if the file already exists
            using (StreamWriter logWriter = new StreamWriter(logPath, true))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Apply a preset theme to the page (optional, can be omitted if only shapes are targeted)
                    page.PresetTheme = PresetThemeValue.Bubble;
                    page.PresetThemeVariant = PresetThemeVariantValue.Variant1;

                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Apply a preset theme to the shape
                        shape.PresetTheme = PresetThemeValue.Bubble;
                        shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;

                        // Log the theme application event with timestamp and shape identifier
                        string timestamp = DateTime.Now.ToString("o");
                        logWriter.WriteLine($"{timestamp}\tShapeID:{shape.ID}");
                    }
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