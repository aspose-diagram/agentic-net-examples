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
            // Load the Visio diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                int violationCount = 0;

                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Determine a readable page name (Page.Name is a string)
                    string pageName = !string.IsNullOrEmpty(page.Name) ? page.Name : "(Unnamed Page)";

                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve the DistanceFromGround value (in points) from the 3D format
                        double distance = shape.ThreeDFormat.DistanceFromGround.Value;

                        // Check if the distance exceeds the allowed maximum (100 points)
                        if (distance > 100.0)
                        {
                            violationCount++;
                            Console.WriteLine($"Violation: Shape ID {shape.ID} on page '{pageName}' has DistanceFromGround = {distance} points (exceeds 100).");
                        }
                    }
                }

                // Summary of validation results
                if (violationCount == 0)
                {
                    Console.WriteLine("All shapes have DistanceFromGround within the allowed limit (≤ 100 points).");
                }
                else
                {
                    Console.WriteLine($"Total violations found: {violationCount}");
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}