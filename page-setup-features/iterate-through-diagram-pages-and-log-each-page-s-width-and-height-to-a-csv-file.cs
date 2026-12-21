using System;
using System.IO;
using System.Globalization;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file and output CSV file paths
        string inputPath = "input.vsdx";
        string outputPath = "pages.csv";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Open a StreamWriter for the CSV output
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    // Write CSV header
                    writer.WriteLine("PageIndex,Width,Height");

                    // Iterate through each page and log its dimensions
                    int pageIndex = 0;
                    foreach (Page page in diagram.Pages)
                    {
                        // Retrieve page width and height (in inches)
                        double width = page.PageSheet.PageProps.PageWidth.Value;
                        double height = page.PageSheet.PageProps.PageHeight.Value;

                        // Write the data as a CSV line using invariant culture for consistency
                        writer.WriteLine($"{pageIndex},{width.ToString(CultureInfo.InvariantCulture)},{height.ToString(CultureInfo.InvariantCulture)}");

                        pageIndex++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}