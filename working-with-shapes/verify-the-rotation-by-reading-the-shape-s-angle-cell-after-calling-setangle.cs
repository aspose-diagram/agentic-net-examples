using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output Visio file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Find the first non‑deleted shape on the page
                Shape targetShape = null;
                foreach (Shape shp in page.Shapes)
                {
                    if (shp.Del == BOOL.False)
                    {
                        targetShape = shp;
                        break;
                    }
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("No non‑deleted shapes found on the first page.");
                    return;
                }

                // Desired rotation angle in degrees
                double desiredAngle = 45.0;

                // Apply rotation using SetAngle
                targetShape.SetAngle(desiredAngle);

                // Read back the Angle cell value from the shape's XForm
                double actualAngle = targetShape.XForm.Angle.Value;

                // Output verification results
                Console.WriteLine($"Desired angle: {desiredAngle} degrees");
                Console.WriteLine($"Actual angle read from shape: {actualAngle} degrees");

                // Simple verification check
                if (Math.Abs(actualAngle - desiredAngle) > 0.001)
                {
                    throw new Exception("Angle verification failed: the shape's Angle cell does not match the set value.");
                }
                else
                {
                    Console.WriteLine("Angle verification succeeded.");
                }

                // Save the modified diagram (optional)
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}