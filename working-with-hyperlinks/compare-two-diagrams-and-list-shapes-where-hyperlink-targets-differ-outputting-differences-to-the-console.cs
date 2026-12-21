using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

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

        Diagram diagram1;
        Diagram diagram2;

        // Load first diagram
        try
        {
            diagram1 = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram '{inputPath}': {ex.Message}");
            return;
        }

        // Load second diagram
        try
        {
            diagram2 = new Diagram(secondPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram '{secondPath}': {ex.Message}");
            return;
        }

        // Compare pages and shapes
        try
        {
            int pageCount = Math.Min(diagram1.Pages.Count, diagram2.Pages.Count);
            for (int p = 0; p < pageCount; p++)
            {
                Page page1 = diagram1.Pages[p];
                Page page2 = diagram2.Pages[p];

                // Iterate through shapes on the first page
                foreach (Aspose.Diagram.Shape shape1 in page1.Shapes)
                {
                    long shapeId = shape1.ID;

                    // Retrieve the corresponding shape from the second diagram
                    Aspose.Diagram.Shape shape2 = page2.Shapes.GetShape(shapeId);
                    if (shape2 == null)
                    {
                        Console.WriteLine($"Page {p + 1}, Shape ID {shapeId}: Shape not found in second diagram.");
                        continue;
                    }

                    // Determine hyperlink counts
                    int count1 = shape1.Hyperlinks?.Count ?? 0;
                    int count2 = shape2.Hyperlinks?.Count ?? 0;
                    int maxCount = Math.Max(count1, count2);

                    // Compare each hyperlink entry
                    for (int h = 0; h < maxCount; h++)
                    {
                        Aspose.Diagram.Hyperlink link1 = null;
                        Aspose.Diagram.Hyperlink link2 = null;

                        if (shape1.Hyperlinks != null && h < count1)
                            link1 = shape1.Hyperlinks[h];
                        if (shape2.Hyperlinks != null && h < count2)
                            link2 = shape2.Hyperlinks[h];

                        bool differs = false;

                        if (link1 == null || link2 == null)
                        {
                            differs = true;
                        }
                        else
                        {
                            // Compare address
                            if ((link1.Address?.Value ?? string.Empty) != (link2.Address?.Value ?? string.Empty))
                                differs = true;
                            // Compare sub-address
                            else if ((link1.SubAddress?.Value ?? string.Empty) != (link2.SubAddress?.Value ?? string.Empty))
                                differs = true;
                            // Compare description
                            else if ((link1.Description?.Value ?? string.Empty) != (link2.Description?.Value ?? string.Empty))
                                differs = true;
                            // Compare NewWindow flag
                            else if (link1.NewWindow?.Value != link2.NewWindow?.Value)
                                differs = true;
                        }

                        if (differs)
                        {
                            Console.WriteLine($"Page {p + 1}, Shape ID {shapeId}, Hyperlink index {h + 1} differs.");
                            if (link1 != null)
                            {
                                Console.WriteLine($"  First diagram - Address: {link1.Address?.Value}, SubAddress: {link1.SubAddress?.Value}, Description: {link1.Description?.Value}, NewWindow: {link1.NewWindow?.Value}");
                            }
                            else
                            {
                                Console.WriteLine("  First diagram - No hyperlink at this index.");
                            }

                            if (link2 != null)
                            {
                                Console.WriteLine($"  Second diagram - Address: {link2.Address?.Value}, SubAddress: {link2.SubAddress?.Value}, Description: {link2.Description?.Value}, NewWindow: {link2.NewWindow?.Value}");
                            }
                            else
                            {
                                Console.WriteLine("  Second diagram - No hyperlink at this index.");
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during comparison: {ex.Message}");
        }
    }
}