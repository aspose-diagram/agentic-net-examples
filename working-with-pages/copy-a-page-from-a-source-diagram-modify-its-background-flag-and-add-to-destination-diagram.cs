using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string sourcePath = "source.vsdx";
        string destinationPath = "destination.vsdx";
        string outputPath = "output.vsdx";

        // Verify source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Input file does not exist: {sourcePath}");
            return;
        }

        // Verify destination file exists
        if (!File.Exists(destinationPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {destinationPath}");
            return;
        }

        try
        {
            // Load source diagram inside a using block
            using (Diagram sourceDiagram = new Diagram(sourcePath))
            {
                // Load destination diagram inside a using block
                using (Diagram destDiagram = new Diagram(destinationPath))
                {
                    // Copy all masters from source to destination (avoid duplicates)
                    foreach (Master srcMaster in sourceDiagram.Masters)
                    {
                        // Check if master already exists in destination by name
                        bool exists = false;
                        foreach (Master dstMaster in destDiagram.Masters)
                        {
                            if (dstMaster.NameU == srcMaster.NameU)
                            {
                                exists = true;
                                break;
                            }
                        }
                        if (!exists)
                        {
                            destDiagram.Masters.Add(srcMaster);
                        }
                    }

                    // Retrieve the first page from the source diagram
                    if (sourceDiagram.Pages.Count == 0)
                    {
                        Console.Error.WriteLine("Source diagram contains no pages to copy.");
                        return;
                    }
                    Page srcPage = sourceDiagram.Pages[0];

                    // Create a new page and copy the source page's content
                    Page newPage = new Page();
                    newPage.Copy(srcPage);

                    // Assign a unique ID to the new page
                    int maxId = 0;
                    foreach (Page p in destDiagram.Pages)
                    {
                        if (p.ID > maxId)
                            maxId = p.ID;
                    }
                    newPage.ID = maxId + 1;

                    // Optionally give the copied page a new name
                    newPage.Name = srcPage.Name + "_Copy";

                    // Modify the background flag of the copied page
                    newPage.Background = BOOL.True;

                    // Add the new page to the destination diagram
                    destDiagram.Pages.Add(newPage);

                    // Save the modified destination diagram to the output file
                    destDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }

            Console.WriteLine("Page copied, background flag modified, and saved successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}