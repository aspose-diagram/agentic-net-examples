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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page; create a new blank page if necessary
                Page page;
                if (diagram.Pages.Count == 0)
                {
                    // Determine the next page ID
                    int maxId = 0;
                    foreach (Page p in diagram.Pages)
                    {
                        if (p.ID > maxId) maxId = p.ID;
                    }
                    // Create and add a new page
                    Page newPage = new Page(maxId + 1);
                    diagram.Pages.Add(newPage);
                    page = newPage;
                }
                else
                {
                    // Use the first existing page
                    page = diagram.Pages[0];
                }

                // Add a rectangle shape that will serve as the watermark
                // Parameters: pinX, pinY, width, height, master name, isCalculate
                long watermarkId = page.AddShape(1.0, 1.0, 5.0, 2.0, "Rectangle", false);

                // Retrieve the newly added shape
                Shape watermarkShape = page.Shapes.GetShape(watermarkId);

                // Add watermark text
                watermarkShape.Text.Value.Add(new Txt("CONFIDENTIAL"));

                // Set semi‑transparent fill so underlying content remains visible
                watermarkShape.Fill.FillForegndTrans.Value = 0.5; // 50% transparency

                // Send the watermark to the back layer so it does not obscure other shape text
                page.SendToBack(watermarkId);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}