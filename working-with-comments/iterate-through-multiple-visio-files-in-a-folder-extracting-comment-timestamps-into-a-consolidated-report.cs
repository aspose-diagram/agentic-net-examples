using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output report file path
        string outputReportPath = "report.txt";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Prepare a StringBuilder for the consolidated report
        StringBuilder reportBuilder = new StringBuilder();
        // Write CSV header
        reportBuilder.AppendLine("FileName,PageName,CommentID,ReviewerID,ReviewerName,CommentDateUTC,CommentText");

        // Get all Visio files in the folder (common extension)
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string filePath in visioFiles)
        {
            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(filePath);

                // Build a map of reviewer IDs to reviewer names for the current diagram
                var reviewerMap = new Dictionary<int, string>();
                foreach (Reviewer reviewer in diagram.DocumentSheet.Reviewers)
                {
                    // Reviewer.IX holds the reviewer index (int)
                    int reviewerId = reviewer.IX;
                    // Reviewer.Name.Value holds the name
                    string reviewerName = reviewer.Name.Value ?? "Unknown";
                    reviewerMap[reviewerId] = reviewerName;
                }

                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each annotation (comment) on the page
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        // Retrieve comment details
                        int commentId = annotation.MarkerIndex.Value;
                        int reviewerId = annotation.ReviewerID.Value;
                        string reviewerName = reviewerMap.ContainsKey(reviewerId) ? reviewerMap[reviewerId] : "Unknown";

                        // Annotation.Date.Value returns DateTime (stored as UTC or local)
                        DateTime commentDate = annotation.Date.Value;
                        // Ensure UTC representation
                        string commentDateUtc = commentDate.ToUniversalTime().ToString("u");

                        // Retrieve comment text, replace line breaks with spaces
                        string commentText = annotation.Comment.Value?.Replace("\r", " ").Replace("\n", " ") ?? string.Empty;

                        // Page name is a plain string
                        string pageName = page.Name ?? "Unnamed";

                        // Append a line to the report (CSV format)
                        reportBuilder.AppendLine($"{Path.GetFileName(filePath)},{pageName},{commentId},{reviewerId},\"{reviewerName}\",{commentDateUtc},\"{commentText}\"");
                    }
                }
            }
            catch (Exception ex)
            {
                // Log any errors encountered while processing a file
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }

        try
        {
            // Write the consolidated report to the output file
            File.WriteAllText(outputReportPath, reportBuilder.ToString());
            Console.WriteLine($"Report generated successfully at: {outputReportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write report file: {ex.Message}");
        }
    }
}