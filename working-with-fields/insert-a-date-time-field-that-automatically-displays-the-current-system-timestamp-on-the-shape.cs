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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                // Find the first non‑deleted shape on the page
                Shape targetShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.False)
                    {
                        targetShape = shape;
                        break;
                    }
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("No non‑deleted shape found on the first page.");
                    return;
                }

                // Create a new field that displays the current system timestamp
                Field dateTimeField = new Field();

                // Set the field type to Undefined so Visio evaluates the formula
                dateTimeField.Type.Value = TypeFieldValue.Undefined;

                // Use the NOW() function to get the current date and time
                dateTimeField.Value.Ufev.F = "NOW()";
                dateTimeField.Value.Ufev.Unit = MeasureConst.Undefined;

                // Optional: set a display format (e.g., "dd/mm/yyyy hh:mm:ss")
                dateTimeField.Format.Val = "dd/mm/yyyy hh:mm:ss";
                dateTimeField.Format.Ufev.Unit = MeasureConst.Undefined;

                // Add the field to the shape's Fields collection
                targetShape.Fields.Add(dateTimeField);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}