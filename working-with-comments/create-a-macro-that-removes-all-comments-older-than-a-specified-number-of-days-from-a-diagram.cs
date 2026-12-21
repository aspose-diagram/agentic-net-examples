using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Guard to ensure the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Number of days; comments older than this will be removed
        int daysThreshold = 30;

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Access the annotations (comments) collection for the page
                    var annotations = page.PageSheet.Annotations;

                    // Iterate backwards to safely remove items while iterating
                    for (int i = annotations.Count - 1; i >= 0; i--)
                    {
                        Annotation ann = annotations[i];

                        // Retrieve the comment creation date; fallback to MinValue if null
                        DateTime commentDate = ann.Date?.Value ?? DateTime.MinValue;

                        // If the comment is older than the threshold, remove it
                        if ((DateTime.Now - commentDate).TotalDays > daysThreshold)
                        {
                            annotations.RemoveAt(i);
                        }
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}