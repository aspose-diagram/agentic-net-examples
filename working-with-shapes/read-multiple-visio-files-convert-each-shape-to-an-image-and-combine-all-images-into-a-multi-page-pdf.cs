using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Temporary folder to store shape images
        string outputFolder = "tempImages";
        // Final combined PDF file
        string outputPdfPath = "output.pdf";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the temporary image folder exists
        Directory.CreateDirectory(outputFolder);

        // Collect paths of all exported images
        List<string> imagePaths = new List<string>();

        // Get all Visio files in the input folder
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Process each Visio file
        foreach (string visioFile in visioFiles)
        {
            try
            {
                // Load the Visio diagram
                using (Diagram diagram = new Diagram(visioFile))
                {
                    int pageIndex = 0;
                    // Iterate through pages
                    foreach (Aspose.Diagram.Page page in diagram.Pages)
                    {
                        // Iterate through shapes on the page
                        foreach (Aspose.Diagram.Shape shape in page.Shapes)
                        {
                            // Build a unique image file name for the shape
                            string imageFileName = $"{Path.GetFileNameWithoutExtension(visioFile)}_p{pageIndex}_s{shape.ID}.png";
                            string imagePath = Path.Combine(outputFolder, imageFileName);

                            try
                            {
                                // Export the shape to a PNG image
                                ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                                shape.ToImage(imagePath, imgOptions);
                                imagePaths.Add(imagePath);
                            }
                            catch (Exception ex)
                            {
                                Console.Error.WriteLine($"Error exporting shape ID {shape.ID} from {visioFile}: {ex.Message}");
                            }
                        }
                        pageIndex++;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file {visioFile}: {ex.Message}");
            }
        }

        // Combine all exported images into a multi‑page PDF
        try
        {
            // Create a new PDF document (fully qualified to avoid namespace conflicts)
            Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document();

            foreach (string imgPath in imagePaths)
            {
                // Open the image file as a stream
                using (FileStream imgStream = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
                {
                    // Add a new page for each image
                    Aspose.Pdf.Page pdfPage = pdfDoc.Pages.Add();

                    // Create an image object and assign the stream
                    Aspose.Pdf.Image pdfImage = new Aspose.Pdf.Image();
                    pdfImage.ImageStream = imgStream;

                    // Add the image to the page
                    pdfPage.Paragraphs.Add(pdfImage);
                }
            }

            // Save the combined PDF
            pdfDoc.Save(outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error creating PDF: {ex.Message}");
        }
    }
}