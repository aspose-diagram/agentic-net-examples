using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV report path
        string outputPath = "output.csv";
        // Area threshold (in square points)
        double areaThreshold = 1000.0;

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Prepare a list to hold report rows
            List<string> csvLines = new List<string>();
            // Add CSV header
            csvLines.Add("PageName,ShapeID,ShapeName,Area");

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve width and height (in points)
                    double width = shape.XForm.Width.Value;
                    double height = shape.XForm.Height.Value;
                    double area = width * height;

                    // Check if area exceeds the threshold
                    if (area > areaThreshold)
                    {
                        // Prepare CSV line
                        string line = $"{page.Name},{shape.ID},{shape.Name},{area}";
                        csvLines.Add(line);
                    }
                }
            }

            // Write the CSV report to the output file
            File.WriteAllLines(outputPath, csvLines);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}