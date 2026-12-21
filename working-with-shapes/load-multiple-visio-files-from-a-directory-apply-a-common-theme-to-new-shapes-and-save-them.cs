using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for processed Visio files
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Process each .vsdx file in the input folder
        foreach (string filePath in Directory.GetFiles(inputFolder, "*.vsdx"))
        {
            string fileName = Path.GetFileName(filePath);
            string outputPath = Path.Combine(outputFolder, fileName);

            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Apply a preset theme to each page
                    foreach (Page page in diagram.Pages)
                    {
                        page.PresetTheme = PresetThemeValue.Bubble;

                        // Apply the same theme to each shape on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            shape.PresetTheme = PresetThemeValue.Bubble;
                        }
                    }

                    // Save the modified diagram to the output folder
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }

                Console.WriteLine($"Processed and saved: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}