using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output folders and the regex pattern for property names.
        string inputFolder = "input";
        string outputFolder = "output";
        string pattern = "^Temp_.*$";

        // Verify the input folder exists.
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        // Compile the regular expression once for efficiency.
        Regex regex = new Regex(pattern, RegexOptions.Compiled);

        // Get all Visio files in the input folder.
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in diagramFiles)
        {
            try
            {
                // Load the diagram inside a using block.
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Collect custom properties that match the pattern.
                    List<CustomProp> propsToRemove = new List<CustomProp>();
                    foreach (CustomProp prop in diagram.DocumentProps.CustomProps)
                    {
                        if (regex.IsMatch(prop.Name))
                        {
                            propsToRemove.Add(prop);
                        }
                    }

                    // Remove the matching custom properties.
                    foreach (CustomProp prop in propsToRemove)
                    {
                        diagram.DocumentProps.CustomProps.Remove(prop);
                    }

                    // Prepare the output file path.
                    string fileName = Path.GetFileName(inputPath);
                    string outputPath = Path.Combine(outputFolder, fileName);

                    // Save the modified diagram.
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                    Console.WriteLine($"Processed and saved: {outputPath}");
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during processing.
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}