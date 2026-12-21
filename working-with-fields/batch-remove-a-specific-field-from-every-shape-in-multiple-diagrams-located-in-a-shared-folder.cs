using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing diagrams
        string inputFolder = "inputFolder";
        // Output folder for modified diagrams
        string outputFolder = "outputFolder";
        // The exact field value to remove from shapes
        string targetFieldValue = "TargetField";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder (VSDX format)
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string diagramPath in diagramFiles)
        {
            try
            {
                // Load the diagram
                Diagram diagram = new Diagram(diagramPath);

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Collect fields that match the target value
                        List<Field> fieldsToRemove = new List<Field>();
                        foreach (Field field in shape.Fields)
                        {
                            // Compare the field's displayed value
                            if (field.Value != null && field.Value.Val == targetFieldValue)
                            {
                                fieldsToRemove.Add(field);
                            }
                        }

                        // Remove the collected fields from the shape
                        foreach (Field field in fieldsToRemove)
                        {
                            shape.Fields.Remove(field);
                        }
                    }
                }

                // Prepare output file path
                string outputPath = Path.Combine(outputFolder, Path.GetFileName(diagramPath));

                // Save the modified diagram in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{diagramPath}': {ex.Message}");
            }
        }
    }
}