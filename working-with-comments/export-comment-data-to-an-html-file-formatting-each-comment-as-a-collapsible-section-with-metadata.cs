using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing comments.
        string inputPath = "input.vsdx";
        // Output HTML file that will contain the exported comments.
        string outputPath = "comments.html";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Build a map of reviewer IX (ID) to reviewer names.
                Dictionary<int, string> reviewerMap = new Dictionary<int, string>();
                foreach (Reviewer reviewer in diagram.DocumentSheet.Reviewers)
                {
                    // Reviewer.IX is the identifier for the reviewer.
                    int id = reviewer.IX;
                    string name = reviewer.Name?.Value ?? "Unknown";
                    reviewerMap[id] = name;
                }

                // Prepare a StringBuilder for the HTML content.
                StringBuilder html = new StringBuilder();

                // Write basic HTML structure.
                html.AppendLine("<!DOCTYPE html>");
                html.AppendLine("<html>");
                html.AppendLine("<head>");
                html.AppendLine("<meta charset=\"utf-8\"/>");
                html.AppendLine("<title>Diagram Comments Export</title>");
                html.AppendLine("<style>");
                html.AppendLine("details { margin-bottom: 1em; }");
                html.AppendLine("summary { font-weight: bold; cursor: pointer; }");
                html.AppendLine("</style>");
                html.AppendLine("</head>");
                html.AppendLine("<body>");
                html.AppendLine("<h1>Comments Export</h1>");

                // Iterate through each page and its annotations (comments).
                foreach (Page page in diagram.Pages)
                {
                    // Use the page name directly (page.Name is a plain string).
                    string pageName = !string.IsNullOrEmpty(page.Name) ? page.Name : "Unnamed Page";
                    html.AppendLine($"<h2>{EscapeHtml(pageName)}</h2>");

                    // Access annotations via the PageSheet.
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        // Retrieve comment metadata using the correct properties.
                        string commentText = annotation.Comment?.Value ?? string.Empty;
                        int reviewerId = annotation.ReviewerID?.Value ?? -1;
                        string reviewerName = reviewerMap.ContainsKey(reviewerId) ? reviewerMap[reviewerId] : "Unknown";
                        DateTime commentDate = annotation.Date?.Value ?? DateTime.MinValue;
                        int shapeId = annotation.ShapeID;

                        // Build a collapsible section for the comment.
                        html.AppendLine("<details>");
                        html.AppendLine($"<summary>Shape ID {shapeId} – {EscapeHtml(reviewerName)} on {commentDate:G}</summary>");
                        html.AppendLine($"<p>{EscapeHtml(commentText)}</p>");
                        html.AppendLine("</details>");
                    }
                }

                // Close HTML tags.
                html.AppendLine("</body>");
                html.AppendLine("</html>");

                // Write the HTML content to the output file.
                File.WriteAllText(outputPath, html.ToString(), Encoding.UTF8);
                Console.WriteLine($"Comments exported successfully to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // Helper method to escape HTML special characters.
    private static string EscapeHtml(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        return input.Replace("&", "&amp;")
                    .Replace("<", "&lt;")
                    .Replace(">", "&gt;")
                    .Replace("\"", "&quot;")
                    .Replace("'", "&#39;");
    }
}