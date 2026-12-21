using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output PDF report file
        string outputPdfPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // List to hold rotation info for shapes with Fixed (Parallel) RotationType
        var rotationInfos = new List<string>();

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape has a Fixed RotationType (interpreted as Parallel)
                        if (shape.ThreeDFormat.RotationType.Value == RotationTypeValue.Parallel)
                        {
                            // Retrieve rotation angles (default to 0 if null)
                            double rotX = shape.ThreeDFormat.RotationXAngle.Value;
                            double rotY = shape.ThreeDFormat.RotationYAngle.Value;
                            double rotZ = shape.ThreeDFormat.RotationZAngle.Value;

                            // Build a summary line for this shape
                            string info = $"Shape ID: {shape.ID}, Name: {shape.Name}, RotationX: {rotX}, RotationY: {rotY}, RotationZ: {rotZ}, Type: Parallel";
                            rotationInfos.Add(info);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        try
        {
            // Create a new PDF document using Aspose.Pdf (fully qualified names)
            Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document();

            // Add a page to the PDF
            Aspose.Pdf.Page pdfPage = pdfDoc.Pages.Add();

            // Add a title fragment
            Aspose.Pdf.Text.TextFragment title = new Aspose.Pdf.Text.TextFragment("Rotation Settings Report");
            title.TextState.FontSize = 16;
            title.TextState.FontStyle = Aspose.Pdf.Text.FontStyles.Bold;
            pdfPage.Paragraphs.Add(title);

            // Add a blank line after the title
            pdfPage.Paragraphs.Add(new Aspose.Pdf.Text.TextFragment(Environment.NewLine));

            // Add each shape's rotation info as a separate text fragment
            foreach (string line in rotationInfos)
            {
                Aspose.Pdf.Text.TextFragment fragment = new Aspose.Pdf.Text.TextFragment(line);
                fragment.TextState.FontSize = 12;
                pdfPage.Paragraphs.Add(fragment);
            }

            // Save the PDF report
            pdfDoc.Save(outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error generating PDF report: {ex.Message}");
            return;
        }

        Console.WriteLine($"PDF report generated successfully: {outputPdfPath}");
    }
}