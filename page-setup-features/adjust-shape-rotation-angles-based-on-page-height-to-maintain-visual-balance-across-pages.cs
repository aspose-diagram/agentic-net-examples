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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Determine a reference page height (use the first page's height)
            double referenceHeight = 0.0;
            if (diagram.Pages.Count > 0)
            {
                Page firstPage = diagram.Pages[0];
                referenceHeight = firstPage.PageSheet.PageProps.PageHeight.Value;
            }

            // Guard against zero reference height
            if (referenceHeight == 0.0)
            {
                Console.Error.WriteLine("Reference page height is zero; cannot compute scaling factor.");
                return;
            }

            // Iterate through each page
            foreach (Page page in diagram.Pages)
            {
                // Get current page height
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Compute scaling factor based on page height
                double factor = pageHeight / referenceHeight;

                // Adjust rotation angle for each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Ensure the shape has an Angle cell
                    if (shape.XForm != null && shape.XForm.Angle != null)
                    {
                        // Retrieve current angle (in degrees)
                        double currentAngle = shape.XForm.Angle.Value;

                        // Apply scaling factor
                        double newAngle = currentAngle * factor;

                        // Set the new rotation angle
                        shape.XForm.Angle.Value = newAngle;
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}