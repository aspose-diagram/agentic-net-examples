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

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Get the first page (assumes at least one page exists)
            Page page = diagram.Pages[0];

            // Ensure the page contains at least one shape
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("No shapes found in the diagram.");
                return;
            }

            // Retrieve the first shape on the page
            Shape firstShape = page.Shapes[0];

            // Create a custom property named "Category"
            Prop categoryProp = new Prop();
            categoryProp.Name = "Category";
            categoryProp.Label.Value = "Category";
            categoryProp.Value.Val = "Finance";               // Example value
            categoryProp.Type.Value = TypePropValue.String;   // Set the property type

            // Add the custom property to the shape
            firstShape.Props.Add(categoryProp);

            // Query and list all shapes that share the same "Category" value
            string targetValue = "Finance";
            Console.WriteLine($"Shapes with Category = '{targetValue}':");

            foreach (Page pg in diagram.Pages)
            {
                foreach (Shape shp in pg.Shapes)
                {
                    // Skip deleted shapes
                    if (shp.Del == BOOL.True)
                        continue;

                    // Look for a "Category" property with the target value
                    foreach (Prop p in shp.Props)
                    {
                        if (p.Name == "Category" && p.Value != null && p.Value.Val == targetValue)
                        {
                            Console.WriteLine($"- Shape ID {shp.ID} on page '{pg.Name}'");
                            break;
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}