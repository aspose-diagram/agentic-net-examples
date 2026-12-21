using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VSD files
        string inputFolder = "input";
        // Output folder for processed files
        string outputFolder = "output";
        // Deprecated font name to replace
        string deprecatedFont = "OldFont";
        // Modern equivalent font name
        string replacementFont = "NewFont";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all VSD files in the input folder
        string[] vsdFiles = Directory.GetFiles(inputFolder, "*.vsd");

        foreach (string inputPath in vsdFiles)
        {
            try
            {
                // Load the diagram
                Diagram diagram = new Diagram(inputPath);

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Iterate through all character runs in the shape
                        for (int i = 0; i < shape.Chars.Count; i++)
                        {
                            Aspose.Diagram.Char ch = shape.Chars[i];
                            // Replace deprecated font with the modern equivalent
                            if (ch.FontName.Value == deprecatedFont)
                            {
                                ch.FontName.Value = replacementFont;
                            }
                        }
                    }
                }

                // Build output file path
                string fileName = Path.GetFileNameWithoutExtension(inputPath);
                string outputPath = Path.Combine(outputFolder, fileName + "_updated.vsd");

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsd);
                Console.WriteLine($"Processed and saved: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}