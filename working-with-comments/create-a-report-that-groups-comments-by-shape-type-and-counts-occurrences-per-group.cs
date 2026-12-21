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
        // Output report file
        string outputReportPath = "outputReport.txt";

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

            // Dictionary to hold comment counts per shape type
            Dictionary<string, int> commentCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Ensure the page has annotations collection
                if (page.PageSheet?.Annotations == null)
                    continue;

                // Iterate through each comment (annotation) on the page
                foreach (Annotation ann in page.PageSheet.Annotations)
                {
                    // Determine the shape associated with the comment
                    Shape shape = null;
                    try
                    {
                        // ShapeID is an int; GetShape expects a long ID
                        shape = page.Shapes.GetShape((long)ann.ShapeID);
                    }
                    catch
                    {
                        // If shape retrieval fails, leave shape as null
                    }

                    // Determine a readable shape type name
                    string shapeType;
                    if (shape != null && shape.Master != null && !string.IsNullOrEmpty(shape.Master.Name))
                    {
                        shapeType = shape.Master.Name;
                    }
                    else if (shape != null)
                    {
                        // Fallback to generic shape type identifier
                        shapeType = "Shape_" + shape.ID;
                    }
                    else
                    {
                        shapeType = "NoShape";
                    }

                    // Increment count for this shape type
                    if (commentCounts.ContainsKey(shapeType))
                        commentCounts[shapeType]++;
                    else
                        commentCounts[shapeType] = 1;
                }
            }

            // Write the report to the output file
            using (StreamWriter writer = new StreamWriter(outputReportPath, false))
            {
                writer.WriteLine("Comments grouped by shape type:");
                foreach (var kvp in commentCounts)
                {
                    writer.WriteLine($"Shape Type: {kvp.Key}, Comments: {kvp.Value}");
                }
            }

            Console.WriteLine($"Report generated successfully at: {outputReportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}