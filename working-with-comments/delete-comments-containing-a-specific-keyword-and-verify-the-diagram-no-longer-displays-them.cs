using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";
        // Keyword to identify comments to delete
        string keyword = "TODO";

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
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Collect annotations that contain the keyword
                    List<Annotation> toRemove = new List<Annotation>();
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        string commentText = annotation.Comment?.Value ?? string.Empty;
                        if (commentText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            toRemove.Add(annotation);
                        }
                    }

                    // Remove the identified annotations from the page
                    foreach (Annotation annotation in toRemove)
                    {
                        page.PageSheet.Annotations.Remove(annotation);
                    }
                }

                // Verify that no remaining comments contain the keyword
                bool anyRemaining = false;
                foreach (Page page in diagram.Pages)
                {
                    foreach (Annotation annotation in page.PageSheet.Annotations)
                    {
                        string commentText = annotation.Comment?.Value ?? string.Empty;
                        if (commentText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            anyRemaining = true;
                            break;
                        }
                    }
                    if (anyRemaining) break;
                }

                if (anyRemaining)
                {
                    Console.Error.WriteLine("Failed to delete all comments containing the keyword.");
                }
                else
                {
                    Console.WriteLine("All comments containing the keyword have been successfully deleted.");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}