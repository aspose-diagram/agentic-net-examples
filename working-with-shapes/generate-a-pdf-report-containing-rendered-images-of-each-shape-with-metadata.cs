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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Create a new PDF document (Aspose.Pdf types are fully qualified)
            Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document();

            // Iterate through each page in the diagram
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                // Iterate through each shape on the page
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Prepare image save options for PNG format
                    ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);

                    // Generate a temporary file path for the shape image
                    string tempImagePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.png");

                    // Render the shape to a PNG file
                    shape.ToImage(tempImagePath, imgOptions);

                    // Open the rendered image as a stream
                    using (FileStream imgStream = new FileStream(tempImagePath, FileMode.Open, FileAccess.Read))
                    {
                        // Add a new page to the PDF for this shape
                        Aspose.Pdf.Page pdfPage = pdfDoc.Pages.Add();

                        // Insert the shape image into the PDF page
                        Aspose.Pdf.Image pdfImage = new Aspose.Pdf.Image();
                        pdfImage.ImageStream = imgStream;
                        pdfImage.FixWidth = 400; // Scale width as needed
                        pdfPage.Paragraphs.Add(pdfImage);

                        // Build metadata text for the shape
                        string shapeText = shape.Text?.Value?.Text ?? string.Empty;
                        string masterName = shape.Master != null ? shape.Master.Name : "N/A";
                        string metadata = $"Shape ID: {shape.ID}\n" +
                                          $"Name: {shape.Name}\n" +
                                          $"Master: {masterName}\n" +
                                          $"Text: {shapeText}";

                        // Add metadata text below the image
                        Aspose.Pdf.Text.TextFragment tf = new Aspose.Pdf.Text.TextFragment(metadata);
                        tf.Margin.Top = 10;
                        pdfPage.Paragraphs.Add(tf);
                    }

                    // Delete the temporary image file
                    try
                    {
                        File.Delete(tempImagePath);
                    }
                    catch
                    {
                        // Ignore any errors during cleanup
                    }
                }
            }

            // Save the assembled PDF report
            pdfDoc.Save(outputPdfPath);
            Console.WriteLine($"PDF report generated: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}