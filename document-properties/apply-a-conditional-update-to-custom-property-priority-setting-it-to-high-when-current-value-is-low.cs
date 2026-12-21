using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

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
            Diagram diagram = new Diagram(inputPath);

            // Access document custom properties
            var customProps = diagram.DocumentProps.CustomProps;
            bool updated = false;

            // Find the "Priority" custom property and update its value if needed
            for (int i = 0; i < customProps.Count; i++)
            {
                var prop = customProps[i];
                if (prop.Name == "Priority")
                {
                    if (prop.CustomValue.ValueString == "Low")
                    {
                        prop.CustomValue.ValueString = "High";
                        updated = true;
                    }
                    break;
                }
            }

            // Save the diagram (whether updated or not)
            diagram.Save(outputPath, SaveFileFormat.Vsdx);

            // Inform the user about the result
            if (updated)
                Console.WriteLine("Priority property updated to High and diagram saved.");
            else
                Console.WriteLine("Priority property not found or not set to Low; diagram saved unchanged.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}