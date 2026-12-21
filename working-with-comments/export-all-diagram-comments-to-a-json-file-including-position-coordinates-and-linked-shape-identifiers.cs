using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON file path
        string outputPath = "comments.json";

        // Verify the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare a list to hold comment information for JSON serialization
                var commentList = new List<object>();

                // Iterate over each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Access page-level annotations (comments) via the PageSheet
                    foreach (Annotation ann in page.PageSheet.Annotations)
                    {
                        // Retrieve the comment text; handle possible nulls safely
                        string text = ann.Comment?.Value ?? string.Empty;

                        // Position coordinates are not directly available on Annotation;
                        // default to 0.0 for both X and Y as placeholders.
                        double x = 0.0;
                        double y = 0.0;

                        // ShapeID links the comment to a shape (0 if not linked)
                        int shapeId = ann.ShapeID;

                        // Build an anonymous object representing the comment data
                        var commentInfo = new
                        {
                            PageName = page.Name ?? "Unnamed",
                            Text = text,
                            X = x,
                            Y = y,
                            ShapeID = shapeId
                        };

                        commentList.Add(commentInfo);
                    }
                }

                // Serialize the comment list to JSON with indentation for readability
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(commentList, jsonOptions);

                // Write the JSON output to the specified file
                File.WriteAllText(outputPath, json);
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}