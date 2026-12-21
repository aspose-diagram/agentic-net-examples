using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing masters
        string inputPath = "input.vsdx";

        // The custom property value to filter masters by
        string targetValue = "TargetValue";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the specified file
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all masters in the diagram
            foreach (Master master in diagram.Masters)
            {
                if (master == null)
                    continue;

                bool matches = false;

                // Masters may contain one or more shapes; inspect each shape's custom properties
                foreach (Shape shape in master.Shapes)
                {
                    if (shape == null)
                        continue;

                    // Ensure the shape has a Props collection before iterating
                    if (shape.Props == null)
                        continue;

                    foreach (Prop prop in shape.Props)
                    {
                        // Compare the property's value with the target value
                        if (prop != null && prop.Value != null && prop.Value.Val == targetValue)
                        {
                            matches = true;
                            break;
                        }
                    }

                    if (matches)
                        break;
                }

                // If a matching property was found, output the master name
                if (matches)
                {
                    Console.WriteLine($"Master Name: {master.Name}");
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