using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Flag that determines whether comments can be edited
        // Set to true to allow editing; false keeps comments locked
        bool unlockFlag = false;

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Access the annotations (comments) collection via PageSheet
                foreach (Annotation annotation in page.PageSheet.Annotations)
                {
                    // Retrieve current comment text
                    string currentText = annotation.Comment.Value;

                    if (unlockFlag)
                    {
                        // Edit the comment text when unlocking is allowed
                        annotation.Comment.Value = currentText + " - edited";
                        Console.WriteLine($"Edited comment ID {annotation.MarkerIndex.Value} on page '{page.Name}'.");
                    }
                    else
                    {
                        // Skip editing and indicate that the comment is locked
                        Console.WriteLine($"Comment ID {annotation.MarkerIndex.Value} on page '{page.Name}' is locked and was not modified.");
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}