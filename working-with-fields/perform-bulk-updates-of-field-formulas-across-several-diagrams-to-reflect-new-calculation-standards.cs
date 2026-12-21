using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing diagrams to process
        string inputFolder = "input";
        // Output folder for updated diagrams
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
            // Determine output file path (same file name in output folder)
            string fileName = Path.GetFileName(inputPath);
            string outputPath = Path.Combine(outputFolder, fileName);

            try
            {
                // Load diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Iterate through all pages
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through all shapes on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Ensure the shape has fields before accessing
                            if (shape.Fields != null && shape.Fields.Count > 0)
                            {
                                // Iterate through each field
                                foreach (Field field in shape.Fields)
                                {
                                    // Example update: replace old formula fragment with new standard
                                    string currentFormula = field.Value.Ufev.F;
                                    if (!string.IsNullOrEmpty(currentFormula) && currentFormula.Contains("OldCalc"))
                                    {
                                        field.Value.Ufev.F = currentFormula.Replace("OldCalc", "NewCalc");
                                        // Reset unit to undefined as part of the update
                                        field.Value.Ufev.Unit = MeasureConst.Undefined;
                                    }
                                }
                            }
                        }
                    }

                    // Save the updated diagram to the output path in VSDX format
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }

                Console.WriteLine($"Processed and saved: {outputPath}");
            }
            catch (Exception ex)
            {
                // Log any errors that occur during processing of this file
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}