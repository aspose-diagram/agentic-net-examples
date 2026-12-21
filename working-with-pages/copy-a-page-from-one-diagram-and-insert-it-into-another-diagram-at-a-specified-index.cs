using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram paths
        string sourcePath = "source.vsdx";
        string targetPath = "target.vsdx";
        // Output diagram path
        string outputPath = "output.vsdx";
        // Index at which the copied page should be inserted (0‑based)
        int insertIndex = 1;

        // Verify input files exist
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Input file does not exist: {sourcePath}");
            return;
        }
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {targetPath}");
            return;
        }

        try
        {
            // Load source diagram
            using (Diagram sourceDiagram = new Diagram(sourcePath))
            {
                // Load target diagram
                using (Diagram targetDiagram = new Diagram(targetPath))
                {
                    // ------------------------------------------------------------
                    // Copy masters from source to target (avoid duplicates)
                    // ------------------------------------------------------------
                    foreach (Master srcMaster in sourceDiagram.Masters)
                    {
                        bool exists = false;
                        foreach (Master tgtMaster in targetDiagram.Masters)
                        {
                            if (tgtMaster.NameU == srcMaster.NameU)
                            {
                                exists = true;
                                break;
                            }
                        }
                        if (!exists)
                        {
                            targetDiagram.Masters.Add(srcMaster);
                        }
                    }

                    // ------------------------------------------------------------
                    // Ensure the source diagram has at least one page
                    // ------------------------------------------------------------
                    if (sourceDiagram.Pages.Count == 0)
                    {
                        Console.Error.WriteLine("Source diagram contains no pages to copy.");
                        return;
                    }

                    // ------------------------------------------------------------
                    // Get the first page from the source diagram
                    // ------------------------------------------------------------
                    Page srcPage = sourceDiagram.Pages[0];

                    // ------------------------------------------------------------
                    // Create a new page and copy the source page into it
                    // ------------------------------------------------------------
                    Page newPage = new Page();
                    newPage.Copy(srcPage);

                    // ------------------------------------------------------------
                    // Assign a unique ID to the new page
                    // ------------------------------------------------------------
                    long maxId = 0;
                    foreach (Page p in targetDiagram.Pages)
                    {
                        if (p.ID > maxId)
                            maxId = p.ID;
                    }
                    // ID property is int, cast from long
                    newPage.ID = (int)(maxId + 1);

                    // ------------------------------------------------------------
                    // Optionally copy the page name (ensure uniqueness if needed)
                    // ------------------------------------------------------------
                    newPage.Name = srcPage.Name;

                    // ------------------------------------------------------------
                    // Add the new page to the target diagram (adds at the end)
                    // ------------------------------------------------------------
                    targetDiagram.Pages.Add(newPage);

                    // ------------------------------------------------------------
                    // Move the newly added page to the requested index
                    // ------------------------------------------------------------
                    // Adjust index to be within valid range
                    if (insertIndex < 0) insertIndex = 0;
                    if (insertIndex >= targetDiagram.Pages.Count)
                        insertIndex = targetDiagram.Pages.Count - 1;

                    // MoveTo repositions the page within the diagram
                    newPage.MoveTo(insertIndex);

                    // ------------------------------------------------------------
                    // Save the modified target diagram
                    // ------------------------------------------------------------
                    targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                    Console.WriteLine($"Page copied and inserted successfully. Output saved to {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
