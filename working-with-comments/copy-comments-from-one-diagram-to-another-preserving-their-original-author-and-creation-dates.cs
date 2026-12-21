using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Path to the source diagram containing the original comments.
        string sourcePath = "source.vsdx";
        // Path to the target diagram that will receive the copied comments.
        string targetPath = "target.vsdx";
        // Path for the resulting diagram with copied comments.
        string outputPath = "output.vsdx";

        // Verify that the source file exists.
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Input file does not exist: {sourcePath}");
            return;
        }

        // Verify that the target file exists.
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {targetPath}");
            return;
        }

        try
        {
            // Load the source diagram.
            using (Diagram sourceDiagram = new Diagram(sourcePath))
            {
                // Load the target diagram.
                using (Diagram targetDiagram = new Diagram(targetPath))
                {
                    // Iterate through each page in the source diagram.
                    foreach (Page sourcePage in sourceDiagram.Pages)
                    {
                        // Find a page in the target diagram with the same name.
                        Page targetPage = null;
                        foreach (Page tp in targetDiagram.Pages)
                        {
                            if (tp.Name == sourcePage.Name)
                            {
                                targetPage = tp;
                                break;
                            }
                        }

                        // If no matching page is found, skip this source page.
                        if (targetPage == null)
                            continue;

                        // Iterate through all annotations (comments) on the source page.
                        foreach (Annotation sourceAnn in sourcePage.PageSheet.Annotations)
                        {
                            // Retrieve the comment text.
                            string commentText = sourceAnn.Comment?.Value ?? string.Empty;

                            // Retrieve the comment position (X, Y). These are read‑only but can be read.
                            double x = sourceAnn.X?.Value ?? 0.0;
                            double y = sourceAnn.Y?.Value ?? 0.0;

                            // Add the comment to the target page at the same coordinates.
                            // AddComment returns void; only the comment text can be set.
                            targetPage.AddComment(x, y, commentText);

                            // NOTE: ReviewerID, creation Date, and other metadata are read‑only
                            // in the Annotation class and cannot be set programmatically.
                            // Therefore only the comment text and position are copied.
                        }
                    }

                    // Save the modified target diagram to the output file.
                    targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }
}