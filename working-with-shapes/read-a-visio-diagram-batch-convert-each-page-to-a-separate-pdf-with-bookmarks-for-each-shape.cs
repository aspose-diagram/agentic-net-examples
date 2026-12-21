using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for PDFs
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);
            int pageIndex = 0;

            // Iterate over each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Build output PDF path for the current page
                string outputPdfPath = Path.Combine(outputFolder, $"Page_{pageIndex + 1}.pdf");

                try
                {
                    // Configure PDF save options to export only the current page
                    PdfSaveOptions pdfOptions = new PdfSaveOptions();
                    pdfOptions.PageIndex = pageIndex;   // zero‑based page index
                    pdfOptions.PageCount = 1;           // export a single page
                    pdfOptions.ExportHiddenPage = false;
                    pdfOptions.TextCompression = PdfTextCompression.Flate;
                    pdfOptions.JpegQuality = 100;
                    pdfOptions.HorizontalResolution = 300;
                    pdfOptions.VerticalResolution = 300;

                    // Save the specific page to PDF
                    diagram.Save(outputPdfPath, pdfOptions);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error saving PDF for page {pageIndex + 1}: {ex.Message}");
                    pageIndex++;
                    continue;
                }

                try
                {
                    // Open the generated PDF with Aspose.Pdf (fully qualified)
                    Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document(outputPdfPath);

                    // The PDF contains a single page; get a reference to it
                    Aspose.Pdf.Page pdfPage = pdfDoc.Pages[1];

                    // Add a bookmark for each shape on the Visio page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Use shape name if available; otherwise fallback to shape ID
                        string bookmarkTitle = !string.IsNullOrEmpty(shape.Name) ? shape.Name : $"Shape_{shape.ID}";

                        // Create a new outline (bookmark) item
                        Aspose.Pdf.OutlineItemCollection bookmark = new Aspose.Pdf.OutlineItemCollection(pdfDoc.Outlines);
                        bookmark.Title = bookmarkTitle;

                        // Set the action to navigate to the page
                        Aspose.Pdf.Annotations.GoToAction goTo = new Aspose.Pdf.Annotations.GoToAction(pdfPage);
                        bookmark.Action = goTo;

                        // Add the bookmark to the document's outline collection
                        pdfDoc.Outlines.Add(bookmark);
                    }

                    // Save the PDF with bookmarks (overwrite the same file)
                    pdfDoc.Save(outputPdfPath);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error adding bookmarks to PDF for page {pageIndex + 1}: {ex.Message}");
                }

                pageIndex++;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}