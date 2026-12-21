using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Get the first page (or active page) of the diagram
            Page page = diagram.ActivePage;

            // Flag to indicate whether a sub‑shape with a parent was found
            bool found = false;

            // Iterate through all shapes on the page
            foreach (Shape shape in page.Shapes)
            {
                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                // Check if the shape has a parent shape (i.e., it is a sub‑shape)
                if (shape.ParentShape != null)
                {
                    Shape parent = shape.ParentShape;

                    // Display sub‑shape information
                    Console.WriteLine($"Sub‑shape ID: {shape.ID}, NameU: {shape.NameU}");

                    // Display parent shape information
                    Console.WriteLine($"Parent shape ID: {parent.ID}, NameU: {parent.NameU}");

                    found = true;
                    break; // Stop after the first match
                }
            }

            if (!found)
            {
                Console.WriteLine("No sub‑shape with a parent was found in the diagram.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}