using System;
using System.IO;
using System.Reflection;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Iterate through each geometry section of the shape
                        foreach (Geom geom in shape.Geoms)
                        {
                            // Iterate through each coordinate (vertex/segment) in the geometry
                            foreach (object coord in geom.CoordinateCol)
                            {
                                // Use reflection to retrieve property names and values
                                Type coordType = coord.GetType();
                                PropertyInfo[] properties = coordType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                                string log = $"Shape ID {shape.ID} - {coordType.Name}: ";

                                foreach (PropertyInfo prop in properties)
                                {
                                    // Get the property value (e.g., X, Y, A, B, C)
                                    object propValue = prop.GetValue(coord);
                                    if (propValue != null)
                                    {
                                        // Attempt to read the .Value of DoubleValue-like objects
                                        PropertyInfo valueProp = propValue.GetType().GetProperty("Value");
                                        if (valueProp != null)
                                        {
                                            object actualValue = valueProp.GetValue(propValue);
                                            log += $"{prop.Name}={actualValue}, ";
                                        }
                                        else
                                        {
                                            // Fallback for non-DoubleValue properties
                                            log += $"{prop.Name}={propValue}, ";
                                        }
                                    }
                                }

                                // Trim trailing comma and space
                                if (log.EndsWith(", "))
                                    log = log.Substring(0, log.Length - 2);

                                Console.WriteLine(log);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}