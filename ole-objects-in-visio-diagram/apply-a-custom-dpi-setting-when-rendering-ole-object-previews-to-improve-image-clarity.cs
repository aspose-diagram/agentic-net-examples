using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing OLE objects.
        string inputPath = "input.vsdx";
        // Folder where preview images will be saved.
        string outputFolder = "output";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through pages with an explicit index.
                int pageIndex = 0;
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page.
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Identify foreign (OLE) shapes that contain object data.
                        if (shape.Type == TypeValue.Foreign &&
                            shape.ForeignData != null &&
                            shape.ForeignData.ObjectData != null &&
                            shape.ForeignData.ObjectData.Length > 0)
                        {
                            // Configure image save options with a custom DPI (Resolution).
                            ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                            saveOptions.Resolution = 300f; // DPI setting for higher clarity.

                            // Build a unique file name for the preview image.
                            string imagePath = Path.Combine(
                                outputFolder,
                                $"page_{pageIndex}_shape_{shape.ID}.png");

                            // Render the OLE object preview to an image file using the custom DPI.
                            shape.ToImage(imagePath, saveOptions);
                        }
                    }

                    pageIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}