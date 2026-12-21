using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Prompt the user for the desired orientation.
        Console.Write("Enter orientation (portrait/landscape): ");
        string? answer = Console.ReadLine();
        string orientationInput = string.IsNullOrWhiteSpace(answer) ? "portrait" : answer.Trim().ToLowerInvariant();

        // Load the diagram, modify orientation, and save.
        try
        {
            // Load the Visio diagram from the input file.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page to modify.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Access the first page (you can iterate all pages if needed).
                Page page = diagram.Pages[0];

                // Set the page orientation based on user input.
                if (orientationInput == "landscape")
                {
                    page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
                }
                else
                {
                    page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Portrait;
                }

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved with {orientationInput} orientation to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}