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

            bool validationFailed = false;

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Process shapes that have hyperlinks
                    if (shape.Hyperlinks != null)
                    {
                        foreach (Hyperlink link in shape.Hyperlinks)
                        {
                            // Retrieve the description text
                            string description = link.Description.Value;

                            // Check for empty or whitespace description
                            if (string.IsNullOrWhiteSpace(description))
                            {
                                Console.Error.WriteLine($"Shape ID {shape.ID} has a hyperlink with an empty description.");
                                validationFailed = true;
                            }
                        }
                    }
                }
            }

            // Report the overall validation result
            if (validationFailed)
                throw new Exception("Validation failed: one or more hyperlinks have empty descriptions.");
            else
                Console.WriteLine("All hyperlinks have non‑empty descriptions.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}