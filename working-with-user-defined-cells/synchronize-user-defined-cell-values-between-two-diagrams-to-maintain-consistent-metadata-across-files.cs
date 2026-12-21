using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        // Output diagram path (synchronized version of the second diagram)
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the first diagram (source of metadata)
            using (Diagram sourceDiagram = new Diagram(inputPath))
            // Load the second diagram (target to be synchronized)
            using (Diagram targetDiagram = new Diagram(secondPath))
            {
                // Iterate through pages by index (assumes corresponding pages)
                int pageCount = Math.Min(sourceDiagram.Pages.Count, targetDiagram.Pages.Count);
                for (int i = 0; i < pageCount; i++)
                {
                    Page sourcePage = sourceDiagram.Pages[i];
                    Page targetPage = targetDiagram.Pages[i];

                    // Iterate each shape in the source page
                    foreach (Shape sourceShape in sourcePage.Shapes)
                    {
                        // Use the shape's universal name to locate the counterpart
                        string shapeNameU = sourceShape.NameU;
                        if (string.IsNullOrEmpty(shapeNameU))
                            continue;

                        Shape targetShape = FindShapeByNameU(targetPage, shapeNameU);
                        if (targetShape == null)
                            continue; // No matching shape; skip synchronization for this shape

                        // Synchronize each user-defined cell
                        foreach (User sourceUser in sourceShape.Users)
                        {
                            // Try to find a matching user-defined cell in the target shape
                            User targetUser = FindUserByNameU(targetShape, sourceUser.NameU);
                            if (targetUser != null)
                            {
                                // Update existing cell value
                                targetUser.Value.Val = sourceUser.Value.Val;
                            }
                            else
                            {
                                // Create a new user-defined cell in the target shape
                                User newUser = new User();
                                newUser.Name = sourceUser.Name;
                                newUser.NameU = sourceUser.NameU;
                                newUser.Value.Val = sourceUser.Value.Val;
                                // Preserve the prompt if present
                                if (sourceUser.Prompt != null && sourceUser.Prompt.Value != null)
                                    newUser.Prompt.Value = sourceUser.Prompt.Value;

                                targetShape.Users.Add(newUser);
                            }
                        }
                    }
                }

                // Refresh the diagram to apply changes
                targetDiagram.Refresh();

                // Save the synchronized diagram
                targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during synchronization: {ex.Message}");
        }
    }

    // Helper method to locate a shape by its universal name within a page
    private static Shape FindShapeByNameU(Page page, string nameU)
    {
        foreach (Shape shape in page.Shapes)
        {
            if (shape.NameU == nameU)
                return shape;
        }
        return null;
    }

    // Helper method to locate a user-defined cell by its universal name within a shape
    private static User FindUserByNameU(Shape shape, string nameU)
    {
        foreach (User user in shape.Users)
        {
            if (user.NameU == nameU)
                return user;
        }
        return null;
    }
}