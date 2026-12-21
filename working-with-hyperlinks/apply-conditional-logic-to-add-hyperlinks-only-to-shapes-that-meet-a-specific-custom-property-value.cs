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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define the custom property name and value to filter shapes
        string targetPropName = "Status";
        string targetPropValue = "Active";

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check if the shape has the target custom property with the required value
                    bool hasTargetProperty = false;
                    foreach (Prop prop in shape.Props)
                    {
                        if (prop.Name == targetPropName && prop.Value != null && prop.Value.Val == targetPropValue)
                        {
                            hasTargetProperty = true;
                            break;
                        }
                    }

                    // If the condition is met, add a hyperlink to the shape
                    if (hasTargetProperty)
                    {
                        // Create a new hyperlink instance
                        Hyperlink link = new Hyperlink();
                        link.Name = "ExampleLink";
                        link.Address.Value = "https://example.com";
                        // Open the link in a new window
                        link.NewWindow.Value = BOOL.True;

                        // Add the hyperlink to the shape's collection
                        shape.Hyperlinks.Add(link);
                    }
                }
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}