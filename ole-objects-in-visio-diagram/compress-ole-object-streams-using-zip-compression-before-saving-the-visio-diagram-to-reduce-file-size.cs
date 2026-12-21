using System;
using System.IO;
using System.IO.Compression;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over all pages
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate over all shapes on the page
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Check if the shape contains OLE (foreign) data
                        if (shape.ForeignData != null && shape.ForeignData.ObjectData != null && shape.ForeignData.ObjectData.Length > 0)
                        {
                            // Compress the OLE object data using ZIP (GZip) compression
                            byte[] originalData = shape.ForeignData.ObjectData;
                            byte[] compressedData = CompressData(originalData);

                            // Replace the original OLE data with the compressed version
                            shape.ForeignData.ObjectData = compressedData;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper method to compress a byte array using GZip (ZIP) compression
    private static byte[] CompressData(byte[] data)
    {
        if (data == null || data.Length == 0)
            return data;

        using (MemoryStream output = new MemoryStream())
        {
            using (GZipStream gzip = new GZipStream(output, CompressionMode.Compress, true))
            {
                gzip.Write(data, 0, data.Length);
            }
            return output.ToArray();
        }
    }
}