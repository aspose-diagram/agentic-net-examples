using System;
using System.IO;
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

        try
        {
            // Load the diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                try
                {
                    // Attempt to set page orientation to Landscape for all pages
                    foreach (Page page in diagram.Pages)
                    {
                        page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
                    }

                    // Save the diagram with the new orientation
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
                catch (Exception ex)
                {
                    // Log the failure of Landscape assignment
                    Console.Error.WriteLine($"Failed to set Landscape orientation: {ex.Message}");

                    try
                    {
                        // Fallback: set page orientation to Portrait for all pages
                        foreach (Page page in diagram.Pages)
                        {
                            page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Portrait;
                        }

                        // Save the diagram with the fallback orientation
                        diagram.Save(outputPath, SaveFileFormat.Vsdx);
                    }
                    catch (Exception exFallback)
                    {
                        // Log any failure during the fallback attempt
                        Console.Error.WriteLine($"Failed to set Portrait orientation: {exFallback.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur while loading the diagram
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}