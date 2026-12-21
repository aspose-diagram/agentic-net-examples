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

        // Verify the input file exists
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
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Access the collection of annotations (comments) on the page
                    var annotations = page.PageSheet.Annotations;
                    if (annotations == null || annotations.Count == 0)
                    {
                        Console.WriteLine($"Page '{page.Name ?? "Unnamed"}' contains no comments.");
                        continue;
                    }

                    // Gather all comment IDs (MarkerIndex values)
                    List<int> commentIds = new List<int>();
                    foreach (Annotation ann in annotations)
                    {
                        commentIds.Add(ann.MarkerIndex.Value);
                    }

                    // Output the number of comments found on the page
                    Console.WriteLine($"Page '{page.Name ?? "Unnamed"}' has {commentIds.Count} comment(s).");

                    // Retrieve each comment by its ID and display detailed information
                    foreach (int id in commentIds)
                    {
                        Annotation found = null;
                        foreach (Annotation ann in annotations)
                        {
                            if (ann.MarkerIndex.Value == id)
                            {
                                found = ann;
                                break;
                            }
                        }

                        if (found != null)
                        {
                            Console.WriteLine($"Comment ID: {id}");
                            Console.WriteLine($"  Text       : {found.Comment?.Value}");
                            Console.WriteLine($"  Reviewer ID: {found.ReviewerID?.Value}");
                            Console.WriteLine($"  Shape ID   : {found.ShapeID}");
                            Console.WriteLine($"  Date       : {found.Date?.Value}");
                        }
                        else
                        {
                            Console.WriteLine($"Comment ID {id} not found.");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}