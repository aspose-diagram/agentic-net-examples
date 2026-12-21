using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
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
            // Load the diagram within a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Determine if the shape is a connector (1‑D shape)
                        if (shape.OneD)
                        {
                            // Enable rerouting for the connector to recalculate its route
                            if (shape.Layout != null && shape.Layout.ConFixedCode != null)
                            {
                                shape.Layout.ConFixedCode.Value = ConFixedCodeValue.RerouteFreely;
                            }
                        }
                        else
                        {
                            // Resize non‑connector shapes by increasing width and height by 20%
                            if (shape.XForm != null && shape.XForm.Width != null && shape.XForm.Height != null)
                            {
                                shape.XForm.Width.Value = shape.XForm.Width.Value * 1.2;
                                shape.XForm.Height.Value = shape.XForm.Height.Value * 1.2;
                            }
                        }
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}