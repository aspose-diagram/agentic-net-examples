using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output path after modifications
        string outputPath = "output.vsdx";

        // Verify input file exists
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
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify dynamic connector shapes by master name
                        if (shape.Master != null && shape.Master.Name == "Dynamic connector")
                        {
                            // Ensure the shape has a Layout object
                            if (shape.Layout != null)
                            {
                                // Set reroute option to enable rerouting
                                shape.Layout.ConFixedCode.Value = ConFixedCodeValue.RerouteFreely;

                                // Validate that reroute is now enabled
                                if (shape.Layout.ConFixedCode.Value != ConFixedCodeValue.RerouteFreely)
                                {
                                    Console.Error.WriteLine($"Reroute not enabled for connector ID {shape.ID} on page {page.ID}.");
                                }
                                else
                                {
                                    Console.WriteLine($"Connector ID {shape.ID} on page {page.ID} successfully set to reroute.");
                                }
                            }
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}