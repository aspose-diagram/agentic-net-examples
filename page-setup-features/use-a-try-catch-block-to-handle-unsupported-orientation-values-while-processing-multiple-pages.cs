using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Example orientation values for each page (some may be unsupported).
                string[] orientations = { "Portrait", "Landscape", "InvalidOrientation" };

                // Process each page in the diagram.
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Retrieve the current page.
                    Page page = diagram.Pages[i];

                    // Determine the orientation to apply (cycle through the array).
                    string orientationToSet = orientations[i % orientations.Length];

                    try
                    {
                        // Map the string value to the corresponding enum.
                        if (orientationToSet.Equals("Portrait", StringComparison.OrdinalIgnoreCase))
                        {
                            page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Portrait;
                        }
                        else if (orientationToSet.Equals("Landscape", StringComparison.OrdinalIgnoreCase))
                        {
                            page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
                        }
                        else
                        {
                            // Throw an exception for unsupported orientation values.
                            throw new ArgumentException($"Orientation '{orientationToSet}' is not supported.");
                        }

                        Console.WriteLine($"Page {i + 1}: Orientation set to '{orientationToSet}'.");
                    }
                    catch (Exception ex)
                    {
                        // Handle unsupported orientation values.
                        Console.Error.WriteLine($"Page {i + 1}: Failed to set orientation '{orientationToSet}'. Error: {ex.Message}");
                    }
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Handle any errors that occur while loading or saving the diagram.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}