using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output PDF file path
        string outputPath = "output.pdf";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect information about each non‑deleted shape
                List<(string PageName, string ShapeName, long ShapeId)> shapeInfos = new List<(string, string, long)>();
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through shapes on the current page
                    for (int i = 0; i < page.Shapes.Count; i++)
                    {
                        Shape shape = page.Shapes[i];
                        // Skip shapes marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        string shapeName = shape.Name;
                        shapeInfos.Add((page.Name, shapeName, shape.ID));
                    }
                }

                // Create a new PDF document (Aspose.Pdf types are used with full qualification)
                Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document();

                // Add the first index page
                Aspose.Pdf.Page indexPage = pdfDoc.Pages.Add();

                // Starting vertical position for index entries (points)
                double yPos = 800;
                double lineHeight = 20;

                // Process each shape to create a detail page and an index entry
                foreach (var info in shapeInfos)
                {
                    // ---------- Detail page ----------
                    Aspose.Pdf.Page detailPage = pdfDoc.Pages.Add();

                    // Add descriptive text to the detail page
                    string detailText = $"Shape: {info.ShapeName}\nPage: {info.PageName}\nShape ID: {info.ShapeId}";
                    Aspose.Pdf.Text.TextFragment detailFragment = new Aspose.Pdf.Text.TextFragment(detailText);
                    detailFragment.Position = new Aspose.Pdf.Text.Position(50, 750);
                    detailPage.Paragraphs.Add(detailFragment);

                    // ---------- Index entry ----------
                    Aspose.Pdf.Text.TextFragment indexFragment = new Aspose.Pdf.Text.TextFragment(info.ShapeName);
                    indexFragment.Position = new Aspose.Pdf.Text.Position(50, yPos);
                    // Note: Linking via Action is omitted for compatibility with the current Aspose.Pdf version
                    indexPage.Paragraphs.Add(indexFragment);

                    // Add a bookmark for the shape
                    Aspose.Pdf.OutlineItemCollection bookmark = new Aspose.Pdf.OutlineItemCollection(pdfDoc.Outlines);
                    bookmark.Title = info.ShapeName;
                    bookmark.Action = new Aspose.Pdf.Annotations.GoToAction(detailPage);
                    pdfDoc.Outlines.Add(bookmark);

                    // Move to the next line position
                    yPos -= lineHeight;

                    // If the current index page runs out of space, create a new one
                    if (yPos < 50)
                    {
                        indexPage = pdfDoc.Pages.Add();
                        yPos = 800;
                    }
                }

                // Save the assembled PDF document
                pdfDoc.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
