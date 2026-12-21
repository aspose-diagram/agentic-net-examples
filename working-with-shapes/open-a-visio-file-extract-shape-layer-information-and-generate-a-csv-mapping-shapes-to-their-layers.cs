using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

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

            // Prepare to write CSV output
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // Write CSV header
                writer.WriteLine("ShapeId,ShapeName,LayerName");

                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Build a map of layer index to layer name for quick lookup
                    Dictionary<int, string> layerMap = new Dictionary<int, string>();
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        // Layer.Name is a Str2Value; use its Value property
                        layerMap[layer.IX] = layer.Name.Value;
                    }

                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve shape identifier and name (use NameU if available)
                        long shapeId = shape.ID;
                        string shapeName = shape.NameU ?? "";

                        // Get the semicolon‑separated list of layer indices the shape belongs to
                        string layerMember = shape.LayerMem?.LayerMember?.Value ?? "";

                        if (string.IsNullOrEmpty(layerMember))
                        {
                            // Shape does not belong to any layer; write an empty layer column
                            writer.WriteLine($"{shapeId},{shapeName},");
                        }
                        else
                        {
                            // Split the list and write a row for each layer membership
                            string[] indices = layerMember.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (string idxStr in indices)
                            {
                                if (int.TryParse(idxStr, out int idx) && layerMap.TryGetValue(idx, out string layerName))
                                {
                                    writer.WriteLine($"{shapeId},{shapeName},{layerName}");
                                }
                                else
                                {
                                    // If the index cannot be parsed or not found, write the raw index
                                    writer.WriteLine($"{shapeId},{shapeName},{idxStr}");
                                }
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"CSV mapping has been saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}