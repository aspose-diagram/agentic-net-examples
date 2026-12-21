using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        string outputPath = "output.vsdx";
        string secondOutputPath = "second_output.vsdx";

        // Verify input files exist.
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

        // Asynchronously load the first diagram.
        Diagram diagram1 = null;
        try
        {
            Task<Diagram> loadTask1 = Task.Run(() => new Diagram(inputPath));
            diagram1 = loadTask1.GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram from {inputPath}: {ex.Message}");
            return;
        }

        // Asynchronously load the second diagram.
        Diagram diagram2 = null;
        try
        {
            Task<Diagram> loadTask2 = Task.Run(() => new Diagram(secondPath));
            diagram2 = loadTask2.GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram from {secondPath}: {ex.Message}");
            return;
        }

        // Prepare page size adjustments in parallel for the first diagram.
        try
        {
            List<Page> pages1 = new List<Page>();
            foreach (Page p in diagram1.Pages)
                pages1.Add(p);

            Parallel.ForEach(pages1, page =>
            {
                // Set page size to 8.5 x 11 inches.
                page.PageSheet.PageProps.PageWidth.Value = 8.5;
                page.PageSheet.PageProps.PageHeight.Value = 11.0;
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error adjusting page sizes for {inputPath}: {ex.Message}");
            return;
        }

        // Prepare page size adjustments in parallel for the second diagram.
        try
        {
            List<Page> pages2 = new List<Page>();
            foreach (Page p in diagram2.Pages)
                pages2.Add(p);

            Parallel.ForEach(pages2, page =>
            {
                // Set page size to 8.5 x 11 inches.
                page.PageSheet.PageProps.PageWidth.Value = 8.5;
                page.PageSheet.PageProps.PageHeight.Value = 11.0;
            });
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error adjusting page sizes for {secondPath}: {ex.Message}");
            return;
        }

        // Save the first diagram after adjustments.
        try
        {
            diagram1.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram to {outputPath}: {ex.Message}");
            return;
        }

        // Save the second diagram after adjustments.
        try
        {
            diagram2.Save(secondOutputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram to {secondOutputPath}: {ex.Message}");
            return;
        }

        Console.WriteLine("Diagrams processed and saved successfully.");
    }
}