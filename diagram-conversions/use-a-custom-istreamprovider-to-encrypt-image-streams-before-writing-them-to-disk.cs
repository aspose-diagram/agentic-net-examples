using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using System.Security.Cryptography;

class SimpleEncryptStreamProvider : IStreamProvider
{
    private readonly string _outputFolder;
    private const byte EncryptionKey = 0xAA; // Simple XOR key

    public SimpleEncryptStreamProvider(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    // Called before the image data is written. Provide a temporary memory stream.
    public void InitStream(StreamProviderOptions options)
    {
        // Use a memory stream to capture the image data.
        options.Stream = new MemoryStream();
    }

    // Called after the image data has been written to the provided stream.
    public void CloseStream(StreamProviderOptions options)
    {
        // Ensure we have a memory stream with data.
        if (options.Stream is not MemoryStream ms)
            return;

        // Get the raw image bytes.
        byte[] rawData = ms.ToArray();

        // Simple XOR encryption.
        for (int i = 0; i < rawData.Length; i++)
        {
            rawData[i] ^= EncryptionKey;
        }

        // Determine the target file path using the default path supplied by Aspose.
        string targetPath = Path.Combine(_outputFolder, options.DefaultPath);

        // Ensure the directory exists.
        string targetDir = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrEmpty(targetDir))
        {
            Directory.CreateDirectory(targetDir);
        }

        // Write the encrypted data to disk.
        try
        {
            File.WriteAllBytes(targetPath, rawData);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write encrypted image '{targetPath}': {ex.Message}");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";

        // Folder where encrypted images will be stored.
        string outputFolder = "encrypted_images";

        // Output HTML file.
        string outputHtmlPath = "output.html";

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
            // Load the diagram inside a using block as required.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure HTML save options with a custom stream provider.
                HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                htmlOptions.StreamProvider = new SimpleEncryptStreamProvider(outputFolder);

                // Save the diagram to HTML; images will be processed by the stream provider.
                diagram.Save(outputHtmlPath, htmlOptions);
            }

            Console.WriteLine("Diagram exported to HTML with encrypted images successfully.");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing.
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}