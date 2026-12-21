using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output PDF path
        string outputPdfPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Prepare timestamp string
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Iterate through all pages and shapes to update text
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Ensure the shape has a Text object
                    if (shape.Text != null)
                    {
                        // Retrieve existing plain text
                        string existingText = shape.Text.Value.Text ?? string.Empty;

                        // Build new text with timestamp prefix
                        string newText = $"{timestamp} {existingText}";

                        // Clear current text collection
                        shape.Text.Value.Clear();

                        // Add the new text
                        shape.Text.Value.Add(new Txt(newText));
                    }
                }
            }

            // Set up PDF save options
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;

            // Save the updated diagram as PDF
            diagram.Save(outputPdfPath, pdfOptions);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}