using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output folder paths
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Define ISO 216 A-series sizes in millimeters (width x height)
        List<(double WidthMm, double HeightMm)> isoSizes = new List<(double, double)>
        {
            (841, 1189), // A0
            (594, 841),  // A1
            (420, 594),  // A2
            (297, 420),  // A3
            (210, 297)   // A4
        };

        // Tolerance for size comparison in millimeters
        const double toleranceMm = 0.5;

        // Process each Visio file in the input folder
        string[] files = Directory.GetFiles(inputFolder, "*.vsdx");
        foreach (string filePath in files)
        {
            try
            {
                // Load the diagram
                Diagram diagram = new Diagram(filePath);

                bool allPagesValid = true;

                // Validate each page's dimensions against ISO 216 sizes
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions in inches
                    double widthInches = page.PageSheet.PageProps.PageWidth.Value;
                    double heightInches = page.PageSheet.PageProps.PageHeight.Value;

                    // Convert dimensions to millimeters
                    double widthMm = widthInches * 25.4;
                    double heightMm = heightInches * 25.4;

                    bool matchesIso = false;

                    // Check against each ISO size (allow portrait or landscape)
                    foreach (var iso in isoSizes)
                    {
                        if (Math.Abs(widthMm - iso.WidthMm) <= toleranceMm && Math.Abs(heightMm - iso.HeightMm) <= toleranceMm)
                        {
                            matchesIso = true;
                            break;
                        }
                        if (Math.Abs(widthMm - iso.HeightMm) <= toleranceMm && Math.Abs(heightMm - iso.WidthMm) <= toleranceMm)
                        {
                            matchesIso = true;
                            break;
                        }
                    }

                    if (!matchesIso)
                    {
                        Console.Error.WriteLine($"File '{Path.GetFileName(filePath)}' has a page with non‑ISO dimensions (Width: {widthMm:F1} mm, Height: {heightMm:F1} mm).");
                        allPagesValid = false;
                        break;
                    }
                }

                // If all pages are valid, export the diagram to PDF
                if (allPagesValid)
                {
                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(filePath) + ".pdf");
                    diagram.Save(outputPath, SaveFileFormat.Pdf);
                    Console.WriteLine($"Exported '{Path.GetFileName(filePath)}' to PDF successfully.");
                }
                else
                {
                    Console.WriteLine($"Skipping export for '{Path.GetFileName(filePath)}' due to invalid page size.");
                }
            }
            catch (Exception ex)
            {
                // Report any errors that occur during loading or saving
                Console.Error.WriteLine($"Error processing file '{Path.GetFileName(filePath)}': {ex.Message}");
            }
        }
    }
}