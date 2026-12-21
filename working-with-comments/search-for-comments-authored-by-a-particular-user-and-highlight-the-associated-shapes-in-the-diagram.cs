using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";
        // Author name whose comments should be highlighted
        string targetAuthor = "John Doe";

        // Verify that the input file exists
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
                // Collect reviewer IDs that match the target author name
                List<int> reviewerIds = new List<int>();
                foreach (Reviewer reviewer in diagram.DocumentSheet.Reviewers)
                {
                    // Reviewer.Name is a Str2Value; retrieve its string value
                    string name = reviewer.Name?.Value ?? string.Empty;
                    if (string.Equals(name, targetAuthor, StringComparison.OrdinalIgnoreCase))
                    {
                        // Reviewer.IX is an integer index
                        reviewerIds.Add(reviewer.IX);
                    }
                }

                if (reviewerIds.Count == 0)
                {
                    Console.WriteLine($"No reviewer found with name '{targetAuthor}'.");
                }

                // Iterate through each page and its annotations (comments)
                foreach (Page page in diagram.Pages)
                {
                    // Annotations are stored in the page's PageSheet
                    foreach (Annotation ann in page.PageSheet.Annotations)
                    {
                        // Retrieve the reviewer ID from the annotation
                        int revId = ann.ReviewerID.Value;

                        // Process only annotations authored by the target reviewer(s)
                        if (!reviewerIds.Contains(revId))
                            continue;

                        // Retrieve the shape ID linked to the annotation
                        int shapeId = ann.ShapeID;

                        // Retrieve the shape by its ID (GetShape expects a long)
                        Shape shape = page.Shapes.GetShape((long)shapeId);
                        if (shape == null)
                            continue;

                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Highlight the shape: red outline, thicker line, yellow fill
                        shape.Line.LineColor.Value = "#FF0000";      // Red line color
                        shape.Line.LineWeight.Value = 0.03;          // Thicker line (in inches)
                        shape.Fill.FillForegnd.Value = "#FFFF00";    // Yellow fill
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
