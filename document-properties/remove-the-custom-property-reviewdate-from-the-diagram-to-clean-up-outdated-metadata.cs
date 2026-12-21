using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block to ensure proper disposal
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the collection of custom document properties
                CustomPropCollection customProps = diagram.DocumentProps.CustomProps;

                // Locate the custom property named "ReviewDate"
                CustomProp? reviewDateProp = null;
                foreach (CustomProp prop in customProps)
                {
                    if (prop.Name == "ReviewDate")
                    {
                        reviewDateProp = prop;
                        break;
                    }
                }

                // Remove the property if it was found
                if (reviewDateProp != null)
                {
                    customProps.Remove(reviewDateProp);
                }

                // Save the cleaned diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}