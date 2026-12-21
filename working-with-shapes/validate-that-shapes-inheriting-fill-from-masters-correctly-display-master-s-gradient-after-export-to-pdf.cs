using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output PDF file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and shapes to validate fill inheritance
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Process only shapes that have an associated master
                        if (shape.Master != null)
                        {
                            Master master = shape.Master;

                            // Retrieve the visual definition shape of the master (first shape in the master collection)
                            Shape masterShape = master.Shapes[0];

                            // Compare fill pattern inheritance
                            bool patternMatches = shape.InheritFill.FillPattern.Value == masterShape.Fill.FillPattern.Value;

                            // Compare gradient enable inheritance
                            bool gradientEnabledMatches = shape.InheritFill.GradientFill.GradientEnabled.Value == masterShape.Fill.GradientFill.GradientEnabled.Value;

                            if (patternMatches && gradientEnabledMatches)
                            {
                                Console.WriteLine($"Shape ID {shape.ID} on page \"{page.NameU}\" correctly inherits fill from master \"{master.Name}\".");
                            }
                            else
                            {
                                Console.Error.WriteLine($"Shape ID {shape.ID} on page \"{page.NameU}\" does NOT correctly inherit fill from master \"{master.Name}\".");
                                if (!patternMatches)
                                    Console.Error.WriteLine("  Fill pattern mismatch.");
                                if (!gradientEnabledMatches)
                                    Console.Error.WriteLine("  Gradient enabled state mismatch.");
                            }
                        }
                    }
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions
                {
                    HorizontalResolution = 300,
                    VerticalResolution = 300,
                    JpegQuality = 100
                };

                // Export the diagram to PDF
                diagram.Save(outputPath, pdfOptions);
                Console.WriteLine($"Diagram successfully exported to PDF: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}