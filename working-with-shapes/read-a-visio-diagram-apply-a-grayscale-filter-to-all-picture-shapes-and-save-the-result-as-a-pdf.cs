using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;
using AsposeImage = Aspose.Drawing.Image;
using AsposeGraphics = Aspose.Drawing.Graphics;
using AsposeBitmap = Aspose.Drawing.Bitmap;
using AsposeColor = Aspose.Drawing.Color;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output PDF file
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify picture (foreign) shapes
                        if (shape.Type == TypeValue.Foreign && shape.ForeignData != null && shape.ForeignData.Value != null && shape.ForeignData.Value.Length > 0)
                        {
                            // Load the original image from the shape's foreign data
                            using (MemoryStream inputStream = new MemoryStream(shape.ForeignData.Value))
                            {
                                AsposeImage srcImage = AsposeImage.FromStream(inputStream);
                                int width = srcImage.Width;
                                int height = srcImage.Height;

                                // Create a bitmap to hold the grayscale result
                                using (AsposeBitmap grayBitmap = new AsposeBitmap(width, height))
                                {
                                    // Prepare graphics object for drawing
                                    using (AsposeGraphics graphics = AsposeGraphics.FromImage(grayBitmap))
                                    {
                                        // Configure grayscale color matrix
                                        ColorMatrix grayMatrix = new ColorMatrix(new float[][]
                                        {
                                            new float[] {0.3f, 0.3f, 0.3f, 0, 0},
                                            new float[] {0.59f, 0.59f, 0.59f, 0, 0},
                                            new float[] {0.11f, 0.11f, 0.11f, 0, 0},
                                            new float[] {0, 0, 0, 1, 0},
                                            new float[] {0, 0, 0, 0, 1}
                                        });

                                        // Apply the color matrix via image attributes
                                        ImageAttributes imgAttr = new ImageAttributes();
                                        imgAttr.SetColorMatrix(grayMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                                        // Draw the original image onto the bitmap using the grayscale attributes
                                        graphics.DrawImage(
                                            srcImage,
                                            new Rectangle(0, 0, width, height),
                                            0,
                                            0,
                                            width,
                                            height,
                                            GraphicsUnit.Pixel,
                                            imgAttr);
                                    }

                                    // Save the grayscale bitmap back to a byte array (PNG format)
                                    using (MemoryStream outputStream = new MemoryStream())
                                    {
                                        grayBitmap.Save(outputStream, ImageFormat.Png);
                                        shape.ForeignData.Value = outputStream.ToArray();
                                    }
                                }
                            }
                        }
                    }
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                pdfOptions.JpegQuality = 100;
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                pdfOptions.ExportHiddenPage = false;

                // Save the modified diagram as PDF
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}