using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output merged diagram path
        string outputPath = "merged.vsdx";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Get all Visio files in the folder
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");
        if (visioFiles.Length == 0)
        {
            Console.Error.WriteLine($"No Visio files found in folder: {inputFolder}");
            return;
        }

        // Create an empty target diagram
        try
        {
            using (Diagram targetDiagram = new Diagram())
            {
                // Combine each source diagram into the target
                foreach (string filePath in visioFiles)
                {
                    try
                    {
                        using (Diagram sourceDiagram = new Diagram(filePath))
                        {
                            targetDiagram.Combine(sourceDiagram);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to combine file '{filePath}': {ex.Message}");
                    }
                }

                // Iterate each page to keep only shapes belonging to the 'Overview' layer
                foreach (Page page in targetDiagram.Pages)
                {
                    // Find the index of the 'Overview' layer on this page
                    int overviewLayerIndex = -1;
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Name.Value == "Overview")
                        {
                            overviewLayerIndex = layer.IX;
                            break;
                        }
                    }

                    // If the page does not contain an 'Overview' layer, skip it
                    if (overviewLayerIndex == -1)
                        continue;

                    // Process shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes already marked for deletion
                        if (shape.Del == BOOL.True)
                            continue;

                        string membership = shape.LayerMem.LayerMember.Value;
                        bool belongsToOverview = false;

                        if (!string.IsNullOrEmpty(membership))
                        {
                            string[] parts = membership.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (string part in parts)
                            {
                                if (part.Trim() == overviewLayerIndex.ToString())
                                {
                                    belongsToOverview = true;
                                    break;
                                }
                            }
                        }

                        // Mark shapes not on the 'Overview' layer for deletion
                        if (!belongsToOverview)
                        {
                            shape.Del = BOOL.True;
                        }
                    }
                }

                // Save the merged diagram
                try
                {
                    targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                    Console.WriteLine($"Merged diagram saved to: {outputPath}");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to save merged diagram: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}