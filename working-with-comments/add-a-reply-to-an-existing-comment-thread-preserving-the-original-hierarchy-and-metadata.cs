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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the existing Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page (adjust index as needed)
            Page page = diagram.Pages[0];

            // Ensure there is at least one existing comment to reply to
            if (page.PageSheet.Annotations.Count == 0)
            {
                Console.Error.WriteLine("No existing comments found on the page.");
                return;
            }

            // Retrieve the first existing annotation (the comment we will reply to)
            Annotation existingAnnotation = page.PageSheet.Annotations[0];

            // Determine the shape associated with the original comment, if any
            Shape? targetShape = null;
            int shapeId = existingAnnotation.ShapeID;
            if (shapeId != 0)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.ID == shapeId)
                    {
                        targetShape = shape;
                        break;
                    }
                }
            }

            // Define the reply text
            string replyText = "This is a reply to the original comment.";

            // Add the reply comment, preserving the original hierarchy by attaching it to the same shape
            if (targetShape != null)
            {
                // Attach reply directly to the shape
                page.AddComment(targetShape, replyText);
            }
            else
            {
                // Fallback: add reply at the same coordinates as the original comment
                double x = existingAnnotation.X.Value;
                double y = existingAnnotation.Y.Value;
                page.AddComment(x, y, replyText);
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}