using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPdfPath = "output.pdf";
        string tempFolder = "temp";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure temporary folder exists
        Directory.CreateDirectory(tempFolder);

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Determine page size from the first page (assumes at least one page)
                Page firstPage = diagram.Pages[0];
                double pageWidth = firstPage.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = firstPage.PageSheet.PageProps.PageHeight.Value;

                // Generate thumbnails for each original page
                List<string> thumbPaths = new List<string>();
                List<string> pageNames = new List<string>();
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    Page srcPage = diagram.Pages[i];
                    // Export the page as a PNG thumbnail
                    ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                    imgOptions.PageIndex = i;
                    imgOptions.PageCount = 1;

                    string thumbPath = Path.Combine(tempFolder, $"thumb_{i}.png");
                    diagram.Save(thumbPath, imgOptions);
                    thumbPaths.Add(thumbPath);
                    pageNames.Add(srcPage.Name);
                }

                // Create an index page
                Page indexPage = new Page();
                indexPage.Name = "Index";

                // Assign a unique ID to the index page
                int maxId = 0;
                foreach (Page p in diagram.Pages)
                {
                    if (p.ID > maxId) maxId = p.ID;
                }
                indexPage.ID = maxId + 1;

                // Add the index page and move it to the first position
                diagram.Pages.Add(indexPage);
                indexPage.MoveTo(0);

                // Layout parameters for thumbnails
                int columns = 3;
                double thumbWidth = 2.0;   // inches
                double thumbHeight = 2.0;  // inches
                double hSpacing = 0.2;     // inches
                double vSpacing = 0.5;     // inches
                double startX = 0.5;
                double startY = pageHeight - 0.5; // start from top

                // Place thumbnails and labels on the index page
                for (int idx = 0; idx < thumbPaths.Count; idx++)
                {
                    int col = idx % columns;
                    int row = idx / columns;

                    double pinX = startX + col * (thumbWidth + hSpacing);
                    double pinY = startY - row * (thumbHeight + vSpacing);

                    // Insert picture shape using the "Picture" master
                    long picShapeId = indexPage.AddShape(pinX, pinY, thumbWidth, thumbHeight, "Picture", false);
                    Shape picShape = indexPage.Shapes.GetShape(picShapeId);
                    // Set the picture fill to the thumbnail file
                    picShape.Fill.FillForegnd.Value = $"\"{thumbPaths[idx]}\"";

                    // Add a label below the thumbnail
                    double labelHeight = 0.2;
                    double labelY = pinY - labelHeight - 0.05; // slight gap below image
                    Shape labelShape = indexPage.AddText(pinX, labelY, thumbWidth, labelHeight, pageNames[idx]);
                    // Clear any existing text and add the page name
                    labelShape.Text.Value.Clear();
                    labelShape.Text.Value.Add(new Txt(pageNames[idx]));
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                pdfOptions.JpegQuality = 100;
                pdfOptions.TextCompression = PdfTextCompression.Flate;
                pdfOptions.ExportHiddenPage = false;

                // Save the diagram (including the index page) as a PDF
                diagram.Save(outputPdfPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }
        finally
        {
            // Clean up temporary thumbnail files
            try
            {
                if (Directory.Exists(tempFolder))
                {
                    foreach (string file in Directory.GetFiles(tempFolder))
                    {
                        File.Delete(file);
                    }
                    Directory.Delete(tempFolder);
                }
            }
            catch
            {
                // Suppress any cleanup errors
            }
        }

        Console.WriteLine("PDF with index page generated successfully.");
    }
}
