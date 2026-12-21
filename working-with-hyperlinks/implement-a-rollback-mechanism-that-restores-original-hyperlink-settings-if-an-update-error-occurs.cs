using System;
using System.IO;
using System.Collections.Generic;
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

        Diagram diagram = null;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Backup structure to store original hyperlink settings per shape
        var backups = new List<(Shape shape, List<Hyperlink> originalLinks)>();

        // Iterate pages and shapes to create backups of existing hyperlinks
        foreach (Page page in diagram.Pages)
        {
            foreach (Shape shape in page.Shapes)
            {
                if (shape.Hyperlinks != null && shape.Hyperlinks.Count > 0)
                {
                    var originalList = new List<Hyperlink>();
                    foreach (Hyperlink link in shape.Hyperlinks)
                    {
                        // Clone hyperlink properties
                        var copy = new Hyperlink();
                        copy.Name = link.Name;
                        copy.Address.Value = link.Address.Value;
                        copy.SubAddress.Value = link.SubAddress.Value;
                        copy.Description.Value = link.Description.Value;
                        copy.NewWindow.Value = link.NewWindow.Value;
                        originalList.Add(copy);
                    }
                    backups.Add((shape, originalList));
                }
            }
        }

        try
        {
            // Update hyperlink settings (example: change address and open in same window)
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Hyperlinks != null && shape.Hyperlinks.Count > 0)
                    {
                        foreach (Hyperlink link in shape.Hyperlinks)
                        {
                            // Example modification – replace address and set NewWindow to false
                            link.Address.Value = "https://updated.example.com";
                            link.NewWindow.Value = BOOL.False;
                        }
                    }
                }
            }

            // Save the updated diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during hyperlink update: {ex.Message}");
            // Rollback: restore original hyperlink collections from backups
            foreach (var backup in backups)
            {
                var shape = backup.shape;
                // Clear current hyperlinks
                shape.Hyperlinks.Clear();
                // Restore original hyperlinks
                foreach (var originalLink in backup.originalLinks)
                {
                    shape.Hyperlinks.Add(originalLink);
                }
            }

            // Attempt to save the rolled-back diagram
            try
            {
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception saveEx)
            {
                Console.Error.WriteLine($"Failed to save rolled-back diagram: {saveEx.Message}");
            }
        }
    }
}