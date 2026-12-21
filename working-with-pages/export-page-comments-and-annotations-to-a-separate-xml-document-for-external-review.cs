using System;
using System.IO;
using System.Xml;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output XML file path
        string outputPath = "output.xml";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Build a map of reviewer IDs to reviewer names
                var reviewerMap = new Dictionary<int, string>();
                foreach (Reviewer reviewer in diagram.DocumentSheet.Reviewers)
                {
                    int id = reviewer.IX;
                    string name = reviewer.Name?.Value ?? "Unknown";
                    reviewerMap[id] = name;
                }

                // Create an XML writer for the output file
                using (XmlWriter writer = XmlWriter.Create(outputPath, new XmlWriterSettings { Indent = true }))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement("Comments");

                    // Iterate through each page in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        // Use the page name or a default if missing
                        string pageName = page.Name ?? "Unnamed";

                        // Iterate through all annotations (comments) on the page
                        foreach (Annotation annotation in page.PageSheet.Annotations)
                        {
                            // Extract comment details
                            string commentText = annotation.Comment?.Value ?? string.Empty;
                            int reviewerId = annotation.ReviewerID?.Value ?? -1;
                            string reviewerName = reviewerMap.ContainsKey(reviewerId) ? reviewerMap[reviewerId] : "Unknown";
                            long shapeId = annotation.ShapeID;
                            DateTime date = annotation.Date?.Value ?? DateTime.MinValue;

                            // Write a Comment element with its details
                            writer.WriteStartElement("Comment");
                            writer.WriteElementString("Page", pageName);
                            writer.WriteElementString("ShapeID", shapeId.ToString());
                            writer.WriteElementString("Reviewer", reviewerName);
                            writer.WriteElementString("Text", commentText);
                            writer.WriteElementString("Date", date.ToString("o"));
                            writer.WriteEndElement(); // Comment
                        }
                    }

                    writer.WriteEndElement(); // Comments
                    writer.WriteEndDocument();
                }
            }

            Console.WriteLine($"Comments exported successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}