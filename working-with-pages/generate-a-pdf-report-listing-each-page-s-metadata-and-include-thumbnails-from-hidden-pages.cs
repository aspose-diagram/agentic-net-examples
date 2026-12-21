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
        // Output PDF report
        string outputPdfPath = "output.pdf";

        // Verify input file exists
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
                // Create a new PDF document (fully qualified Aspose.Pdf types)
                Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document();

                // Iterate over all pages in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    Page page = diagram.Pages[i];

                    // Determine hidden status using UIVisibility property
                    bool isHidden = page.PageSheet.PageProps.UIVisibility.Value == UIVisibilityValue.Hidden;

                    // Add a new page to the PDF for this diagram page's metadata
                    Aspose.Pdf.Page pdfPage = pdfDoc.Pages.Add();

                    // Write page metadata as a text fragment
                    string metaText = $"Page ID: {page.ID}, Name: {page.Name}, Hidden: {isHidden}";
                    Aspose.Pdf.Text.TextFragment tf = new Aspose.Pdf.Text.TextFragment(metaText);
                    pdfPage.Paragraphs.Add(tf);

                    // If the page is hidden, generate a thumbnail and embed it
                    if (isHidden)
                    {
                        // Configure image save options for PNG thumbnail
                        ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                        imgOptions.ExportHiddenPage = true;   // Include hidden pages in export
                        imgOptions.PageIndex = i;            // Export the current page
                        imgOptions.PageCount = 1;            // Export only this page

                        // Save the page image to a memory stream
                        using (MemoryStream ms = new MemoryStream())
                        {
                            diagram.Save(ms, imgOptions);
                            ms.Position = 0; // Reset stream position for reading

                            // Create an Aspose.Pdf image from the stream and add it to the PDF page
                            Aspose.Pdf.Image pdfImage = new Aspose.Pdf.Image();
                            pdfImage.ImageStream = ms;
                            pdfPage.Paragraphs.Add(pdfImage);
                        }
                    }
                }

                // Save the assembled PDF report
                pdfDoc.Save(outputPdfPath);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
