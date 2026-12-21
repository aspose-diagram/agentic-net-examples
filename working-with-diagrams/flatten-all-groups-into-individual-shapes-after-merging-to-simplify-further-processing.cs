using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect pages to avoid modification during enumeration
                List<Page> pages = new List<Page>();
                foreach (Page p in diagram.Pages)
                {
                    pages.Add(p);
                }

                // Process each page
                foreach (Page page in pages)
                {
                    // Collect group shapes first
                    List<Shape> groupShapes = new List<Shape>();
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify group shapes using TypeValue.Group
                        if (shape.Type == TypeValue.Group)
                        {
                            groupShapes.Add(shape);
                        }
                    }

                    // Flatten each group
                    foreach (Shape groupShape in groupShapes)
                    {
                        // Store group's transformation values
                        double groupPinX = groupShape.XForm.PinX.Value;
                        double groupPinY = groupShape.XForm.PinY.Value;
                        double groupLocPinX = groupShape.XForm.LocPinX.Value;
                        double groupLocPinY = groupShape.XForm.LocPinY.Value;

                        // Collect child shapes (make a copy to avoid enumeration issues)
                        List<Shape> childShapes = new List<Shape>();
                        foreach (Shape child in groupShape.Shapes)
                        {
                            childShapes.Add(child);
                        }

                        // Move each child to the page with absolute coordinates
                        foreach (Shape child in childShapes)
                        {
                            double childPinX = child.XForm.PinX.Value;
                            double childPinY = child.XForm.PinY.Value;

                            // Calculate absolute position
                            double absolutePinX = groupPinX + childPinX - groupLocPinX;
                            double absolutePinY = groupPinY + childPinY - groupLocPinY;

                            // Update child's position
                            child.XForm.PinX.Value = absolutePinX;
                            child.XForm.PinY.Value = absolutePinY;

                            // Add child shape directly to the page
                            page.Shapes.Add(child);
                        }

                        // Mark the original group shape as deleted
                        groupShape.Del = BOOL.True;
                    }
                }

                // Save the flattened diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
