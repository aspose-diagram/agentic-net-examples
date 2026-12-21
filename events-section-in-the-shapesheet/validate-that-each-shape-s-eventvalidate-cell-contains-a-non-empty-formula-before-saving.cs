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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            bool validationFailed = false;

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // The EventValidate cell is not part of the Aspose.Diagram API.
                    // As a substitute, we validate the EventDrop cell which is available.
                    // Adjust this logic if a different event cell is required.
                    string eventFormula = shape.Event?.EventDrop?.Ufe?.F;

                    if (string.IsNullOrWhiteSpace(eventFormula))
                    {
                        Console.Error.WriteLine($"Shape ID {shape.ID} ('{shape.Name}') has an empty EventDrop formula (used as substitute for EventValidate).");
                        validationFailed = true;
                    }
                }
            }

            if (validationFailed)
            {
                Console.Error.WriteLine("Validation failed. Diagram will not be saved.");
                return;
            }

            // Save the diagram after successful validation
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}