using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file and output CSV file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.csv";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the Visio diagram
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
            return;
        }

        // Select the first page (index 0)
        int pageIndex = 0;
        Page page;
        try
        {
            page = diagram.Pages[pageIndex];
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error accessing page {pageIndex}: {ex.Message}");
            return;
        }

        // Open the CSV file for writing
        try
        {
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // Write CSV header
                writer.WriteLine("Name,PinX,PinY");

                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Retrieve shape name and position
                    string name = shape.NameU;
                    double pinX = shape.XForm.PinX.Value;
                    double pinY = shape.XForm.PinY.Value;

                    // Write a CSV line for the shape
                    writer.WriteLine($"{name},{pinX},{pinY}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing CSV file: {ex.Message}");
            return;
        }

        // Indicate successful completion
        Console.WriteLine($"Shape information extracted to {outputPath}");
    }
}