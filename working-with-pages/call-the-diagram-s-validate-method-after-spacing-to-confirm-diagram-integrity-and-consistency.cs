using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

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
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure auto‑spacing options (default distances)
                AutoSpaceOptions spacingOptions = new AutoSpaceOptions();
                spacingOptions.DistanceInHorizontal = 0.5;
                spacingOptions.DistanceInVertical = 0.5;

                // Apply auto‑spacing to each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Auto‑space all shapes on the current page
                    page.AutoSpaceShapes(page.Shapes, spacingOptions);
                }

                // -----------------------------------------------------------------
                // Validation substitute:
                // Aspose.Diagram does not provide a Diagram.Validate() method.
                // Perform a simple integrity check by ensuring that shape IDs are
                // unique across all pages. This approximates a consistency check.
                // -----------------------------------------------------------------
                bool validationPassed = true;
                var shapeIdSet = new HashSet<long>();
                var duplicateIds = new List<long>();

                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (!shapeIdSet.Add(shape.ID))
                        {
                            // Duplicate ID found
                            duplicateIds.Add(shape.ID);
                            validationPassed = false;
                        }
                    }
                }

                // Output validation outcome
                if (validationPassed)
                {
                    Console.WriteLine("Diagram validation passed: no duplicate shape IDs detected.");
                }
                else
                {
                    Console.WriteLine("Diagram validation failed: duplicate shape IDs detected.");
                    foreach (long dupId in duplicateIds)
                    {
                        Console.WriteLine($"- Duplicate Shape ID: {dupId}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any unexpected errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}