using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            bool hasUndefinedJumpStyle = false;

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Identify connectors (1-D shapes)
                    if (shape.OneD)
                    {
                        // Ensure the shape has a Layout object
                        if (shape.Layout != null)
                        {
                            // Retrieve the line jump style value
                            var jumpStyle = shape.Layout.ConLineJumpStyle.Value;

                            // Check for undefined line jump style
                            if (jumpStyle == ConLineJumpStyleValue.Undefined)
                            {
                                Console.WriteLine($"Connector ID {shape.ID} on page \"{page.Name}\" has undefined line jump style.");
                                hasUndefinedJumpStyle = true;
                            }
                        }
                        else
                        {
                            // No layout means the jump style cannot be determined
                            Console.WriteLine($"Connector ID {shape.ID} on page \"{page.Name}\" has no layout (treated as undefined line jump style).");
                            hasUndefinedJumpStyle = true;
                        }
                    }
                }
            }

            // Report overall validation result
            if (!hasUndefinedJumpStyle)
            {
                Console.WriteLine("All connectors have defined line jump styles.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}