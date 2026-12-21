using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio files to compare
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Verify that both input files exist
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
            // Load the two diagrams
            Diagram diagram1 = new Diagram(inputPath);
            Diagram diagram2 = new Diagram(secondPath);

            // Retrieve window collections
            var windows1 = diagram1.Windows;
            var windows2 = diagram2.Windows;

            // Compare the number of windows
            if (windows1.Count != windows2.Count)
            {
                Console.WriteLine($"Window count differs: File1={windows1.Count}, File2={windows2.Count}");
            }

            // Determine the number of windows to compare (minimum of both counts)
            int compareCount = Math.Min(windows1.Count, windows2.Count);

            // Iterate through each window by index and compare visibility settings
            for (int i = 0; i < compareCount; i++)
            {
                Window w1 = windows1[i];
                Window w2 = windows2[i];

                // Compare ShowGrid
                if (w1.ShowGrid != w2.ShowGrid)
                {
                    Console.WriteLine($"Window {i}: ShowGrid differs (File1={w1.ShowGrid}, File2={w2.ShowGrid})");
                }

                // Compare ShowGuides
                if (w1.ShowGuides != w2.ShowGuides)
                {
                    Console.WriteLine($"Window {i}: ShowGuides differs (File1={w1.ShowGuides}, File2={w2.ShowGuides})");
                }

                // Compare ShowRulers
                if (w1.ShowRulers != w2.ShowRulers)
                {
                    Console.WriteLine($"Window {i}: ShowRulers differs (File1={w1.ShowRulers}, File2={w2.ShowRulers})");
                }

                // Compare ShowPageBreaks
                if (w1.ShowPageBreaks != w2.ShowPageBreaks)
                {
                    Console.WriteLine($"Window {i}: ShowPageBreaks differs (File1={w1.ShowPageBreaks}, File2={w2.ShowPageBreaks})");
                }

                // Compare DynamicGridEnabled
                if (w1.DynamicGridEnabled != w2.DynamicGridEnabled)
                {
                    Console.WriteLine($"Window {i}: DynamicGridEnabled differs (File1={w1.DynamicGridEnabled}, File2={w2.DynamicGridEnabled})");
                }

                // Compare ShowConnectionPoints
                if (w1.ShowConnectionPoints != w2.ShowConnectionPoints)
                {
                    Console.WriteLine($"Window {i}: ShowConnectionPoints differs (File1={w1.ShowConnectionPoints}, File2={w2.ShowConnectionPoints})");
                }
            }

            // If no differences were reported, indicate that the configurations match
            if (compareCount > 0 && windows1.Count == windows2.Count)
            {
                Console.WriteLine("Window visibility configurations are identical for compared windows.");
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}