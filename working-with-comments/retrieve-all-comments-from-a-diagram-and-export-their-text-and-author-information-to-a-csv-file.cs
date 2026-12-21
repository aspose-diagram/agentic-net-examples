using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "comments.csv";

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
                // Build a map of reviewer IDs to reviewer names
                Dictionary<int, string> reviewerMap = new Dictionary<int, string>();
                foreach (Reviewer reviewer in diagram.DocumentSheet.Reviewers)
                {
                    // Reviewer ID is stored in the IX property
                    int reviewerId = reviewer.IX;
                    string reviewerName = reviewer.Name?.Value ?? string.Empty;
                    if (!reviewerMap.ContainsKey(reviewerId))
                    {
                        reviewerMap.Add(reviewerId, reviewerName);
                    }
                }

                // Prepare a list of CSV lines
                List<string> csvLines = new List<string>();
                // Header row
                csvLines.Add("\"Comment\",\"Author\"");

                // Iterate through all pages and their annotations (comments)
                foreach (Page page in diagram.Pages)
                {
                    // Annotations collection holds comments on the page
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        // Retrieve comment text
                        string commentText = annotation.Comment?.Value ?? string.Empty;
                        // Retrieve reviewer ID and map to author name
                        int reviewerId = annotation.ReviewerID?.Value ?? 0;
                        string authorName = reviewerMap.ContainsKey(reviewerId) ? reviewerMap[reviewerId] : string.Empty;

                        // Escape double quotes in CSV fields
                        string escapedComment = commentText.Replace("\"", "\"\"");
                        string escapedAuthor = authorName.Replace("\"", "\"\"");

                        // Add CSV line
                        csvLines.Add($"\"{escapedComment}\",\"{escapedAuthor}\"");
                    }
                }

                // Write all lines to the output CSV file
                File.WriteAllLines(outputPath, csvLines);
            }
        }
        catch (Exception ex)
        {
            // Output any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}