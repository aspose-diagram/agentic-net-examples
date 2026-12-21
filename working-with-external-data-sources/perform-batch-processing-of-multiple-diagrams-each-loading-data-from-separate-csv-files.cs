using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output folders.
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify the input folder exists.
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        // Process each Visio diagram in the input folder.
        foreach (string diagramPath in Directory.GetFiles(inputFolder, "*.vsdx"))
        {
            // Determine the base file name (without extension).
            string baseName = Path.GetFileNameWithoutExtension(diagramPath);

            // Build the expected CSV file path (same base name, .csv extension).
            string csvPath = Path.Combine(inputFolder, baseName + ".csv");

            // Verify the CSV file exists for the current diagram.
            if (!File.Exists(csvPath))
            {
                Console.Error.WriteLine($"CSV file does not exist for diagram '{diagramPath}'. Expected: {csvPath}");
                continue;
            }

            try
            {
                // Load the Visio diagram inside a using block.
                using (Diagram diagram = new Diagram(diagramPath))
                {
                    // Read CSV data: expected format "ShapeId,NewText".
                    Dictionary<long, string> updates = new Dictionary<long, string>();
                    foreach (string line in File.ReadAllLines(csvPath))
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        string[] parts = line.Split(new char[] { ',' }, 2);
                        if (parts.Length != 2)
                        {
                            Console.Error.WriteLine($"Invalid CSV line in '{csvPath}': {line}");
                            continue;
                        }

                        if (!long.TryParse(parts[0].Trim(), out long shapeId))
                        {
                            Console.Error.WriteLine($"Invalid shape ID in CSV line: {line}");
                            continue;
                        }

                        string newText = parts[1].Trim();
                        updates[shapeId] = newText;
                    }

                    // Apply updates to shapes across all pages.
                    foreach (Page page in diagram.Pages)
                    {
                        foreach (KeyValuePair<long, string> kvp in updates)
                        {
                            Shape shape = page.Shapes.GetShape(kvp.Key);
                            if (shape != null)
                            {
                                // Clear existing text and add new text.
                                shape.Text.Value.Clear();
                                shape.Text.Value.Add(new Txt(kvp.Value));
                            }
                        }
                    }

                    // Save the modified diagram to the output folder.
                    string outputPath = Path.Combine(outputFolder, baseName + ".vsdx");
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                    Console.WriteLine($"Processed and saved diagram: {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing diagram '{diagramPath}': {ex.Message}");
            }
        }
    }
}