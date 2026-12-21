using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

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

            // Add a custom property to the first shape on the first page (if any)
            if (diagram.Pages.Count > 0)
            {
                Page firstPage = diagram.Pages[0];
                if (firstPage.Shapes.Count > 0)
                {
                    Shape firstShape = firstPage.Shapes[0];

                    // Create and configure the custom property
                    Prop customProp = new Prop();
                    customProp.Name = "MyCustomProp";
                    customProp.Value.Val = "InitialValue";
                    customProp.Label.Value = "My Label";
                    customProp.Type.Value = TypePropValue.String;

                    // Add the property to the shape
                    firstShape.Props.Add(customProp);
                }
            }

            // Configure auto-spacing options
            AutoSpaceOptions autoOptions = new AutoSpaceOptions();
            autoOptions.DistanceInHorizontal = 0.5;
            autoOptions.DistanceInVertical = 0.5;

            // Apply auto-spacing to each page
            foreach (Page page in diagram.Pages)
            {
                page.AutoSpaceShapes(page.Shapes, autoOptions);
            }

            // Verify that the custom property still exists after auto-spacing
            bool propExists = false;
            if (diagram.Pages.Count > 0)
            {
                Page firstPage = diagram.Pages[0];
                if (firstPage.Shapes.Count > 0)
                {
                    Shape firstShape = firstPage.Shapes[0];
                    foreach (Prop prop in firstShape.Props)
                    {
                        if (prop.Name == "MyCustomProp")
                        {
                            propExists = true;
                            break;
                        }
                    }
                }
            }

            if (!propExists)
            {
                Console.Error.WriteLine("Custom property was lost after auto-spacing.");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}