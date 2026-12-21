using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;
using AsposeImage = Aspose.Drawing.Image;
using AsposeBitmap = Aspose.Drawing.Bitmap;
using AsposeGraphics = Aspose.Drawing.Graphics;
using AsposeRectangle = Aspose.Drawing.Rectangle;
using AsposeGraphicsUnit = Aspose.Drawing.GraphicsUnit;
using AsposeImageAttributes = Aspose.Drawing.Imaging.ImageAttributes;
using AsposeColorMatrix = Aspose.Drawing.Imaging.ColorMatrix;
using AsposeColorMatrixFlag = Aspose.Drawing.Imaging.ColorMatrixFlag;
using AsposeAdjustType = Aspose.Drawing.Imaging.ColorAdjustType;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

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
                // Iterate over all pages
                for (int pageIdx = 0; pageIdx < diagram.Pages.Count; pageIdx++)
                {
                    Page page = diagram.Pages[pageIdx];

                    // Iterate over all shapes on the page
                    for (int shapeIdx = 0; shapeIdx < page.Shapes.Count; shapeIdx++)
                    {
                        Shape shape = page.Shapes[shapeIdx];

                        // Identify image shapes (foreign objects)
                        if (shape.Type == TypeValue.Foreign && shape.ForeignData != null && shape.ForeignData.Value != null)
                        {
                            // Load the original image bytes into a stream
                            byte[] originalBytes = shape.ForeignData.Value;
                            using (MemoryStream originalStream = new MemoryStream(originalBytes))
                            {
                                // Load the image using Aspose.Drawing
                                using (AsposeImage originalImage = AsposeImage.FromStream(originalStream))
                                {
                                    // Create a bitmap to hold the grayscale result
                                    using (AsposeBitmap grayBitmap = new AsposeBitmap(originalImage.Width, originalImage.Height))
                                    {
                                        // Prepare graphics object for drawing
                                        using (AsposeGraphics graphics = AsposeGraphics.FromImage(grayBitmap))
                                        {
                                            // Define grayscale color matrix
                                            float[][] matrixElements = new float[][]
                                            {
                                                new float[] {0.3f, 0.3f, 0.3f, 0, 0},
                                                new float[] {0.59f, 0.59f, 0.59f, 0, 0},
                                                new float[] {0.11f, 0.11f, 0.11f, 0, 0},
                                                new float[] {0, 0, 0, 1, 0},
                                                new float[] {0, 0, 0, 0, 1}
                                            };
                                            AsposeColorMatrix colorMatrix = new AsposeColorMatrix(matrixElements);

                                            // Set up image attributes with the grayscale matrix
                                            using (AsposeImageAttributes imgAttr = new AsposeImageAttributes())
                                            {
                                                imgAttr.SetColorMatrix(colorMatrix, AsposeColorMatrixFlag.Default, AsposeAdjustType.Bitmap);

                                                // Draw the original image onto the bitmap using the grayscale attributes
                                                graphics.DrawImage(
                                                    originalImage,
                                                    new AsposeRectangle(0, 0, originalImage.Width, originalImage.Height),
                                                    0,
                                                    0,
                                                    originalImage.Width,
                                                    originalImage.Height,
                                                    AsposeGraphicsUnit.Pixel,
                                                    imgAttr);
                                            }
                                        }

                                        // Save the grayscale bitmap back to a byte array
                                        using (MemoryStream grayStream = new MemoryStream())
                                        {
                                            // Preserve original format by using the same raw format
                                            grayBitmap.Save(grayStream, originalImage.RawFormat);
                                            shape.ForeignData.Value = grayStream.ToArray();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                // Export each page as a TIFF file with LZW compression
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    string tiffPath = $"page_{i + 1}.tiff";

                    // Configure image save options for TIFF
                    ImageSaveOptions tiffOptions = new ImageSaveOptions(SaveFileFormat.Tiff);
                    tiffOptions.TiffCompression = TiffCompression.Lzw;
                    tiffOptions.PageIndex = i;
                    tiffOptions.PageCount = 1;

                    // Save the specific page as TIFF
                    diagram.Save(tiffPath, tiffOptions);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}