using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram = null;

        // Asynchronously load the diagram
        try
        {
            Task<Diagram> loadTask = Task.Run(() => new Diagram(inputPath));
            diagram = loadTask.GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
            return;
        }

        // Collect pages into a list for parallel processing
        List<Page> pages = new List<Page>();
        foreach (Page p in diagram.Pages)
        {
            pages.Add(p);
        }

        // Apply a preset theme to each page concurrently
        try
        {
            Parallel.ForEach(pages, page =>
            {
                // Set the preset theme (using a supported enum value)
                page.PresetTheme = PresetThemeValue.Bubble;
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error applying theme: {ex.Message}");
            return;
        }

        // Save the modified diagram
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error saving diagram: {ex.Message}");
        }
    }
}