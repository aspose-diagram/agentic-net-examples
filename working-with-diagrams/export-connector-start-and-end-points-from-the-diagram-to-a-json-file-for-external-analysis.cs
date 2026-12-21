using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output JSON file
        string outputPath = "output.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // List to hold connector point information
                var connectorData = new List<object>();

                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each connection on the page
                    foreach (Connect connection in page.Connects)
                    {
                        // Source and target shape IDs
                        long fromShapeId = connection.FromSheet;
                        long toShapeId = connection.ToSheet;

                        // Retrieve the source and target shapes
                        Shape fromShape = page.Shapes.GetShape(fromShapeId);
                        Shape toShape = page.Shapes.GetShape(toShapeId);

                        // Get center coordinates of the source shape
                        double fromX = fromShape.XForm.PinX.Value;
                        double fromY = fromShape.XForm.PinY.Value;

                        // Get center coordinates of the target shape
                        double toX = toShape.XForm.PinX.Value;
                        double toY = toShape.XForm.PinY.Value;

                        // Store the connector information
                        connectorData.Add(new
                        {
                            PageId = page.ID,
                            FromShapeId = fromShapeId,
                            ToShapeId = toShapeId,
                            FromX = fromX,
                            FromY = fromY,
                            ToX = toX,
                            ToY = toY
                        });
                    }
                }

                // Serialize the data to JSON with indentation
                string json = JsonSerializer.Serialize(connectorData, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to the output file
                File.WriteAllText(outputPath, json);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}