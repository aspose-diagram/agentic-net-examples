using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over all pages
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    Page page = diagram.Pages[i];

                    // Process only background pages
                    if (page.Background == BOOL.True)
                    {
                        // Retrieve page dimensions from the PageSheet
                        double pageWidth = 0;
                        double pageHeight = 0;
                        try
                        {
                            pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                            pageHeight = page.PageSheet.PageProps.PageHeight.Value;
                        }
                        catch (Exception ex)
                        {
                            Console.Error.WriteLine($"Failed to read page size for page '{page.Name}': {ex.Message}");
                            continue;
                        }

                        // Add a solid‑color rectangle that covers the whole page
                        long rectId = page.DrawRectangle(pageWidth / 2, pageHeight / 2, pageWidth, pageHeight);
                        Shape rectShape = page.Shapes.GetShape(rectId);
                        rectShape.Fill.FillPattern.Value = 1;               // Solid fill
                        rectShape.Fill.FillForegnd.Value = "#FFFFFF";      // White color
                        rectShape.Line.LinePattern.Value = LinePatternValue.None; // No border
                        rectShape.SendToBack();                            // Send behind other content

                        // Replace any existing background images (foreign shapes) with solid fill
                        for (int s = 0; s < page.Shapes.Count; s++)
                        {
                            Shape shp = page.Shapes[s];
                            if (shp.Type == TypeValue.Foreign)
                            {
                                try
                                {
                                    // Change fill to solid white to hide the image
                                    shp.Fill.FillPattern.Value = 1;
                                    shp.Fill.FillForegnd.Value = "#FFFFFF";

                                    // Optionally clear the foreign image data
                                    if (shp.ForeignData != null)
                                    {
                                        shp.ForeignData.Value = null;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.Error.WriteLine($"Failed to modify foreign shape ID {shp.ID} on page '{page.Name}': {ex.Message}");
                                }
                            }
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}