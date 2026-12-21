using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing source diagrams
        string inputFolder = "input";
        // Output master diagram file
        string outputPath = "master.vsdx";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Create a new empty master diagram
        try
        {
            using (Diagram masterDiagram = new Diagram())
            {
                // Keep track of masters already added to avoid duplicates
                HashSet<string> addedMasterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Iterate over each Visio file in the input folder
                foreach (string filePath in Directory.GetFiles(inputFolder, "*.vsdx"))
                {
                    // Load source diagram
                    try
                    {
                        using (Diagram sourceDiagram = new Diagram(filePath))
                        {
                            // Ensure the source diagram has at least one page
                            if (sourceDiagram.Pages.Count == 0)
                            {
                                Console.Error.WriteLine($"Source diagram has no pages: {filePath}");
                                continue;
                            }

                            // Get the first page from the source diagram
                            Page sourcePage = sourceDiagram.Pages[0];

                            // Copy all masters used by the source diagram into the master diagram
                            foreach (Master srcMaster in sourceDiagram.Masters)
                            {
                                if (!addedMasterNames.Contains(srcMaster.Name))
                                {
                                    // Clone the master and add it to the master diagram
                                    Master clonedMaster = (Master)srcMaster.Clone();
                                    masterDiagram.Masters.Add(clonedMaster);
                                    addedMasterNames.Add(clonedMaster.Name);
                                }
                            }

                            // Create a new page in the master diagram and copy the source page content
                            Page newPage = new Page();
                            newPage.Copy(sourcePage);

                            // Preserve the original page ID
                            newPage.ID = sourcePage.ID;

                            // Add the copied page to the master diagram
                            masterDiagram.Pages.Add(newPage);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
                    }
                }

                // Save the combined master diagram
                try
                {
                    masterDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                    Console.WriteLine($"Master diagram saved to: {outputPath}");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error saving master diagram: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to create master diagram: {ex.Message}");
        }
    }
}