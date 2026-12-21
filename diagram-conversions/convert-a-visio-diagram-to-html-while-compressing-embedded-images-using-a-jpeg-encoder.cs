using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;
using AsposeImage = Aspose.Drawing.Image;
using AsposeImageFormat = Aspose.Drawing.Imaging.ImageFormat;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output folder for HTML and compressed images.
        string outputFolder = "output";

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML export options.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();

                // Assign a custom stream provider that compresses images to JPEG.
                htmlOptions.StreamProvider = new JpegStreamProvider(outputFolder);

                // Save the diagram as HTML. Images will be written as JPEG by the provider.
                string htmlPath = Path.Combine(outputFolder, "output.html");
                diagram.Save(htmlPath, htmlOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}

// Custom stream provider that converts generated images to JPEG.
class JpegStreamProvider : IStreamProvider
{
    private readonly string _outputFolder;

    public JpegStreamProvider(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    // Called before Aspose writes image data; provide a memory stream to capture it.
    public void InitStream(StreamProviderOptions options)
    {
        options.Stream = new MemoryStream();
    }

    // Called after Aspose finishes writing; convert the captured image to JPEG.
    public void CloseStream(StreamProviderOptions options)
    {
        if (options.Stream is MemoryStream ms)
        {
            ms.Position = 0;

            // Load the image (originally PNG) from the memory stream.
            using (AsposeImage img = AsposeImage.FromStream(ms))
            {
                // Determine JPEG file name based on the original resource name.
                string baseName = Path.GetFileNameWithoutExtension(options.DefaultPath ?? Guid.NewGuid().ToString());
                string jpegPath = Path.Combine(_outputFolder, baseName + ".jpg");

                // Ensure the directory for the image exists.
                Directory.CreateDirectory(Path.GetDirectoryName(jpegPath) ?? _outputFolder);

                // Save the image as JPEG.
                img.Save(jpegPath, AsposeImageFormat.Jpeg);
            }
        }
    }
}