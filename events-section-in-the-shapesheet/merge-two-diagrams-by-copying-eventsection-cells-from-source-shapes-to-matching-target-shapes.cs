using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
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
            // Load target diagram (the one that will receive the event cells)
            using (Diagram targetDiagram = new Diagram(inputPath))
            {
                // Load source diagram (the one providing the event cells)
                using (Diagram sourceDiagram = new Diagram(secondPath))
                {
                    // Iterate through each page in the source diagram
                    for (int pageIdx = 0; pageIdx < sourceDiagram.Pages.Count; pageIdx++)
                    {
                        // Ensure the target diagram has a corresponding page
                        if (pageIdx >= targetDiagram.Pages.Count)
                            continue;

                        Page srcPage = sourceDiagram.Pages[pageIdx];
                        Page tgtPage = targetDiagram.Pages[pageIdx];

                        // Iterate through each shape on the source page
                        foreach (Shape srcShape in srcPage.Shapes)
                        {
                            // Skip deleted shapes
                            if (srcShape.Del == BOOL.True)
                                continue;

                            // Find a matching shape on the target page by NameU
                            Shape matchingShape = null;
                            foreach (Shape candidate in tgtPage.Shapes)
                            {
                                if (candidate.Del == BOOL.True)
                                    continue;

                                if (candidate.NameU == srcShape.NameU)
                                {
                                    matchingShape = candidate;
                                    break;
                                }
                            }

                            // If no matching shape is found, continue to next source shape
                            if (matchingShape == null)
                                continue;

                            try
                            {
                                // Copy EventDrop formula
                                matchingShape.Event.EventDrop.Ufe.F = srcShape.Event.EventDrop.Ufe.F;
                                // Copy EventDblClick formula
                                matchingShape.Event.EventDblClick.Ufe.F = srcShape.Event.EventDblClick.Ufe.F;
                                // Copy EventXFMod formula
                                matchingShape.Event.EventXFMod.Ufe.F = srcShape.Event.EventXFMod.Ufe.F;
                                // Copy EventMultiDrop formula
                                matchingShape.Event.EventMultiDrop.Ufe.F = srcShape.Event.EventMultiDrop.Ufe.F;
                            }
                            catch (Exception ex)
                            {
                                Console.Error.WriteLine($"Error copying events for shape '{srcShape.NameU}': {ex.Message}");
                            }
                        }
                    }
                }

                // Save the merged diagram
                targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine("Diagrams merged successfully.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}