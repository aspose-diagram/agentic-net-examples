using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Globalization;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the base diagram.
        string inputPath = "input.vsdx";
        // Output SVG file after drawing the circle.
        string outputPath = "output.svg";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram, draw a circle, and export to SVG.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Draw an ellipse with equal width and height (a circle) on the first page.
                diagram.Pages[0].DrawEllipse(1, 1, 2, 2);

                // Export the diagram to SVG format.
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                diagram.Save(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram processing: {ex.Message}");
            return;
        }

        // Verify the SVG file was created.
        if (!File.Exists(outputPath))
        {
            Console.Error.WriteLine($"Failed to create SVG file: {outputPath}");
            return;
        }

        // Read the SVG content.
        string svgContent;
        try
        {
            svgContent = File.ReadAllText(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading SVG file: {ex.Message}");
            return;
        }

        // Search for an <ellipse> element and extract its rx and ry attributes.
        string pattern = @"<ellipse[^>]*\brx\s*=\s*[""'](?<rx>[^""']+)[""'][^>]*\bry\s*=\s*[""'](?<ry>[^""']+)[""']";
        Match match = Regex.Match(svgContent, pattern, RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            Console.Error.WriteLine("Verification failed: <ellipse> element not found in SVG.");
            return;
        }

        // Parse the radii values.
        if (!double.TryParse(match.Groups["rx"].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double rx) ||
            !double.TryParse(match.Groups["ry"].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double ry))
        {
            Console.Error.WriteLine("Verification failed: Unable to parse ellipse radii.");
            return;
        }

        // Check that the radii are equal (circle).
        const double tolerance = 0.001;
        if (Math.Abs(rx - ry) > tolerance)
        {
            Console.Error.WriteLine($"Verification failed: ellipse radii are not equal (rx={rx}, ry={ry}).");
            return;
        }

        // All checks passed.
        Console.WriteLine("SVG verification passed: <ellipse> element with equal radii found.");
    }
}