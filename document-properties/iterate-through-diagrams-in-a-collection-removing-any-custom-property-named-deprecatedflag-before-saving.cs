using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio diagrams
        string inputFolder = "input";
        // Output folder for processed diagrams
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in diagramFiles)
        {
            try
            {
                // Load diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Access document-level custom properties
                    var customProps = diagram.DocumentProps.CustomProps;

                    // Iterate backwards to safely remove matching properties
                    for (int i = customProps.Count - 1; i >= 0; i--)
                    {
                        var prop = customProps[i];
                        if (prop.Name == "DeprecatedFlag")
                        {
                            customProps.Remove(prop);
                        }
                    }

                    // Build output file path preserving original file name
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

                    // Save the modified diagram
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}