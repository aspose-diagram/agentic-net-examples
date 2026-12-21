using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Guard for input file existence
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Sample mapping of reviewer names to roles
                var reviewerRoles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    { "Alice", "Manager" },
                    { "Bob", "Developer" },
                    { "Charlie", "Tester" }
                };

                // Mapping of roles to background color (hex string)
                var roleColors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    { "Manager", "#FFCCCC" },   // Light red
                    { "Developer", "#CCFFCC" }, // Light green
                    { "Tester", "#CCCCFF" }     // Light blue
                };

                // Build a list of reviewer names indexed by their position in the collection
                var reviewerNames = new List<string>();
                foreach (Reviewer reviewer in diagram.DocumentSheet.Reviewers)
                {
                    // Reviewer.Name is a Str2Value; use .Value to get the string
                    string name = reviewer.Name.Value ?? string.Empty;
                    reviewerNames.Add(name);
                }

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all annotations (comments) on the page
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        // Get reviewer ID (index) and resolve reviewer name
                        int reviewerId = annotation.ReviewerID.Value;
                        string reviewerName = string.Empty;
                        if (reviewerId >= 0 && reviewerId < reviewerNames.Count)
                        {
                            reviewerName = reviewerNames[reviewerId];
                        }

                        // Determine role based on reviewer name
                        string role;
                        if (!reviewerRoles.TryGetValue(reviewerName, out role))
                        {
                            // Default role if not found
                            role = "Default";
                        }

                        // Determine background color for the role
                        string colorHex;
                        if (!roleColors.TryGetValue(role, out colorHex))
                        {
                            // Default color if role not mapped
                            colorHex = "#FFFFFF"; // White
                        }

                        // Find the shape that represents the comment using ShapeID
                        long shapeId = (long)annotation.ShapeID;
                        Shape commentShape = null;
                        try
                        {
                            commentShape = page.Shapes.GetShape(shapeId);
                        }
                        catch
                        {
                            // Shape not found; skip this annotation
                            continue;
                        }

                        if (commentShape != null)
                        {
                            // Ensure the shape has a solid fill pattern
                            commentShape.Fill.FillPattern.Value = 1; // Solid fill
                            // Set the background color
                            commentShape.Fill.FillForegnd.Value = colorHex;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}