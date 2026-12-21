using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing ActiveX controls
        string inputPath = "input.vsdx";

        // Verify the input file exists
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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape contains an ActiveX control
                        if (shape.ActiveXControl != null)
                        {
                            // Retrieve control type if available
                            string controlType = "Unknown";
                            try
                            {
                                controlType = shape.ActiveXControl.Type.ToString();
                            }
                            catch (Exception ex)
                            {
                                // Log any errors retrieving the control type
                                Console.Error.WriteLine($"Failed to get control type for shape ID {shape.ID}: {ex.Message}");
                            }

                            // Output shape ID and control type
                            Console.WriteLine($"Shape ID: {shape.ID}, Control Type: {controlType}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}