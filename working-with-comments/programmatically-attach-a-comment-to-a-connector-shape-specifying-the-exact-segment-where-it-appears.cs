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
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Flag to indicate whether a connector was processed
                bool connectorFound = false;

                // Iterate through pages to locate a connector shape
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify a dynamic connector: 1‑D shape with a master named "Dynamic connector"
                        if (shape.OneD && shape.Master != null && shape.Master.Name == "Dynamic connector")
                        {
                            // Example: target the first segment (index 0)
                            int segmentIndex = 0;

                            // Retrieve the connector's geometry to compute a point on the desired segment
                            // For simplicity, use the shape's PinX and PinY as the comment location.
                            // In a real scenario, you would calculate the exact midpoint of the segment.
                            double commentX = shape.XForm.PinX.Value;
                            double commentY = shape.XForm.PinY.Value;

                            // Add a page‑level comment at the calculated coordinates
                            string commentText = $"Comment on connector segment {segmentIndex + 1}";
                            page.AddComment(commentX, commentY, commentText);

                            connectorFound = true;
                            break; // Process only the first matching connector
                        }
                    }

                    if (connectorFound)
                        break;
                }

                if (!connectorFound)
                {
                    Console.Error.WriteLine("No connector shape found in the diagram.");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}