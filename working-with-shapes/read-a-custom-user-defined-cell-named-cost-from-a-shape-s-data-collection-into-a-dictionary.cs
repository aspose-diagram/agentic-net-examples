using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Dictionary to hold shape ID and its Cost value.
        Dictionary<long, string> costDictionary = new Dictionary<long, string>();

        try
        {
            // Load the diagram inside a using block as required.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page.
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes.
                        if (shape.Del == BOOL.True)
                            continue;

                        // Look for a user‑defined cell named "Cost".
                        foreach (User user in shape.Users)
                        {
                            if (user.NameU == "Cost")
                            {
                                // Store the Cost value using the shape's ID as the key.
                                costDictionary[shape.ID] = user.Value.Val;
                                break; // Stop searching other users for this shape.
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        // Output the collected Cost values.
        Console.WriteLine("Shape ID -> Cost");
        foreach (var kvp in costDictionary)
        {
            Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
        }
    }
}