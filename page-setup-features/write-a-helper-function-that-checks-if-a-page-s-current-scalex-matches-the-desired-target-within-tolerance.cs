using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input diagram path.
        string inputPath = "input.vsdx";

        // Verify the input file exists.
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
                // Ensure the diagram contains at least one page.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Retrieve the first page.
                Page page = diagram.Pages[0];

                // Desired ScaleX and tolerance values.
                double targetScaleX = 1.0;   // example target
                double tolerance = 0.01;    // example tolerance

                // Check if the page's ScaleX is within the specified tolerance.
                bool isMatch = IsScaleXWithinTolerance(page, targetScaleX, tolerance);

                // Output the result.
                Console.WriteLine(isMatch
                    ? $"ScaleX is within tolerance of {targetScaleX} (tolerance {tolerance})."
                    : $"ScaleX is NOT within tolerance of {targetScaleX} (tolerance {tolerance}).");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    /// <summary>
    /// Determines whether the specified page's ScaleX matches the target value within the given tolerance.
    /// </summary>
    /// <param name="page">The page to evaluate.</param>
    /// <param name="targetScaleX">The desired ScaleX value.</param>
    /// <param name="tolerance">The acceptable deviation.</param>
    /// <returns>True if the absolute difference is less than or equal to tolerance; otherwise, false.</returns>
    static bool IsScaleXWithinTolerance(Page page, double targetScaleX, double tolerance)
    {
        if (page == null)
        {
            throw new ArgumentNullException(nameof(page));
        }

        // Access the current ScaleX value from the page's print properties.
        double currentScaleX = page.PageSheet.PrintProps.ScaleX.Value;

        // Compare the current value with the target using the tolerance.
        return Math.Abs(currentScaleX - targetScaleX) <= tolerance;
    }
}