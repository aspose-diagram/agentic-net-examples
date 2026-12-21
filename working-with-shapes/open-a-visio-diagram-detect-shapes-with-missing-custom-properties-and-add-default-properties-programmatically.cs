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
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define the default custom property details
                string defaultPropName = "DefaultProp";
                string defaultPropLabel = "Default Property";
                string defaultPropValue = "DefaultValue";

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        bool hasProp = false;

                        // Check if the shape already contains the default property
                        foreach (Prop prop in shape.Props)
                        {
                            if (prop.Name == defaultPropName)
                            {
                                hasProp = true;
                                break;
                            }
                        }

                        // If missing, add the default custom property
                        if (!hasProp)
                        {
                            Prop newProp = new Prop();
                            newProp.Name = defaultPropName;
                            newProp.Label.Value = defaultPropLabel;
                            newProp.Value.Val = defaultPropValue;
                            newProp.Type.Value = TypePropValue.String;
                            shape.Props.Add(newProp);
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}