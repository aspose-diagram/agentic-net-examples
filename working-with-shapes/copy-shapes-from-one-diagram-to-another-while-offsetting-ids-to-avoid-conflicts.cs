using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Path to the source diagram containing shapes to copy.
        string inputPath = "source.vsdx";
        // Path to the target diagram that will receive the copied shapes.
        string secondPath = "target.vsdx";
        // Path for the merged output diagram.
        string outputPath = "merged.vsdx";

        // Verify that the source file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify that the target file exists.
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the source diagram.
            using (Diagram sourceDiagram = new Diagram(inputPath))
            // Load the target diagram.
            using (Diagram targetDiagram = new Diagram(secondPath))
            {
                // Determine the maximum shape ID currently present in the target diagram.
                long maxShapeId = 0;
                foreach (Page targetPageIter in targetDiagram.Pages)
                {
                    foreach (Shape targetShape in targetPageIter.Shapes)
                    {
                        if (targetShape.ID > maxShapeId)
                        {
                            maxShapeId = targetShape.ID;
                        }
                    }
                }

                // Compute the ID offset to apply to copied shapes.
                long idOffset = maxShapeId + 1;

                // Ensure both diagrams contain at least one page.
                if (sourceDiagram.Pages.Count == 0 || targetDiagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("One of the diagrams does not contain any pages.");
                    return;
                }

                // Use the first page of each diagram for the copy operation.
                Page sourcePage = sourceDiagram.Pages[0];
                Page targetPage = targetDiagram.Pages[0];

                // Iterate through each shape on the source page.
                foreach (Shape srcShape in sourcePage.Shapes)
                {
                    // Add the source shape to the target page's shape collection.
                    // This adds a reference copy of the shape.
                    targetPage.Shapes.Add(srcShape);

                    // Retrieve the newly added shape by its original ID.
                    Shape copiedShape = targetPage.Shapes.GetShape(srcShape.ID);

                    // Offset the ID of the copied shape to avoid conflicts.
                    copiedShape.ID = srcShape.ID + idOffset;

                    // Note: If the shape contains connectors or references to other shape IDs,
                    // additional logic would be required to update those references.
                }

                // Save the merged diagram to the specified output path.
                targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Shapes copied and diagram saved successfully.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}