using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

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

            bool anyFlagged = false;

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Identify connectors (1‑D shapes)
                    if (shape.OneD)
                    {
                        // Default to PageDefault when layout or jump style is missing
                        ConLineJumpStyleValue jumpStyle = ConLineJumpStyleValue.PageDefault;

                        if (shape.Layout != null && shape.Layout.ConLineJumpStyle != null)
                        {
                            jumpStyle = shape.Layout.ConLineJumpStyle.Value;
                        }

                        // Flag connectors without an explicit jump style
                        if (jumpStyle == ConLineJumpStyleValue.PageDefault ||
                            jumpStyle == ConLineJumpStyleValue.Undefined)
                        {
                            anyFlagged = true;
                            Console.WriteLine($"Connector ID {shape.ID} on Page ID {page.ID} lacks explicit line jump style (value: {jumpStyle}).");
                        }
                    }
                }
            }

            if (!anyFlagged)
            {
                Console.WriteLine("No connectors without explicit line jump style were found.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}