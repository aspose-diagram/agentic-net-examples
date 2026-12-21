using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output CSV report
        string outputPath = "output.csv";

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

            // Prepare CSV rows with header
            List<string> csvRows = new List<string>();
            csvRows.Add("ShapeID,NameU,Text");

            // Iterate through each page
            foreach (Page page in diagram.Pages)
            {
                // Find the index of the 'Analysis' layer on this page
                int analysisLayerIx = -1;
                foreach (Layer layer in page.PageSheet.Layers)
                {
                    if (layer.Name.Value == "Analysis")
                    {
                        analysisLayerIx = layer.IX;
                        break;
                    }
                }

                // If the layer does not exist on this page, skip it
                if (analysisLayerIx == -1)
                    continue;

                // Iterate through each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Get the layer membership string
                    string layerMember = shape.LayerMem.LayerMember.Value;
                    if (string.IsNullOrEmpty(layerMember))
                        continue;

                    // Determine if the shape belongs to the 'Analysis' layer
                    bool belongsToAnalysis = false;
                    string[] members = layerMember.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string member in members)
                    {
                        if (member.Trim() == analysisLayerIx.ToString())
                        {
                            belongsToAnalysis = true;
                            break;
                        }
                    }

                    if (!belongsToAnalysis)
                        continue;

                    // Retrieve shape information
                    string shapeId = shape.ID.ToString();
                    string nameU = shape.NameU ?? "";

                    // Extract shape text safely
                    string text = "";
                    try
                    {
                        text = shape.Text.Value.Text;
                    }
                    catch
                    {
                        // If text extraction fails, leave it empty
                        text = "";
                    }

                    // Escape commas and quotes for CSV compliance
                    string escapedName = nameU.Contains(",") || nameU.Contains("\"")
                        ? $"\"{nameU.Replace("\"", "\"\"")}\""
                        : nameU;

                    string escapedText = text.Contains(",") || text.Contains("\"")
                        ? $"\"{text.Replace("\"", "\"\"")}\""
                        : text;

                    // Add the row to the CSV collection
                    csvRows.Add($"{shapeId},{escapedName},{escapedText}");
                }
            }

            // Write all rows to the CSV file
            File.WriteAllLines(outputPath, csvRows);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}