using System;
using System.IO;
using System.Data;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output Visio file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create an in‑memory DataTable that represents the target database schema
                DataTable shapePropsTable = new DataTable("ShapeProperties");
                shapePropsTable.Columns.Add("ShapeId", typeof(long));
                shapePropsTable.Columns.Add("ShapeName", typeof(string));
                shapePropsTable.Columns.Add("PropName", typeof(string));
                shapePropsTable.Columns.Add("PropLabel", typeof(string));
                shapePropsTable.Columns.Add("PropValue", typeof(string));

                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked for deletion
                        if (shape.Del == BOOL.True)
                            continue;

                        // Retrieve the shape's name (may be null)
                        string shapeName = shape.Name ?? string.Empty;

                        // Iterate through the custom properties collection of the shape
                        foreach (Prop prop in shape.Props)
                        {
                            // Property name (always a string)
                            string propName = prop.Name ?? string.Empty;

                            // Property label (Str2Value) – may be null
                            string propLabel = prop.Label?.Value ?? string.Empty;

                            // Property value (StrValue) – may be null
                            string propValue = prop.Value?.Val ?? string.Empty;

                            // Add a new row to the DataTable
                            DataRow row = shapePropsTable.NewRow();
                            row["ShapeId"] = shape.ID;
                            row["ShapeName"] = shapeName;
                            row["PropName"] = propName;
                            row["PropLabel"] = propLabel;
                            row["PropValue"] = propValue;
                            shapePropsTable.Rows.Add(row);
                        }
                    }
                }

                // Simulate database insertion by writing each record to the console
                foreach (DataRow row in shapePropsTable.Rows)
                {
                    Console.WriteLine(
                        $"Insert Record -> ShapeId: {row["ShapeId"]}, " +
                        $"Name: {row["ShapeName"]}, " +
                        $"Property: {row["PropName"]}, " +
                        $"Label: {row["PropLabel"]}, " +
                        $"Value: {row["PropValue"]}");
                }

                // Save the (unchanged) diagram to the output path
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error processing Visio file: {ex.Message}");
        }
    }
}