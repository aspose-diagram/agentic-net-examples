using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each SolutionXML element, compress its XML content, and store it back.
                foreach (SolutionXML solutionXml in diagram.SolutionXMLs)
                {
                    if (solutionXml == null || solutionXml.XmlValue == null)
                        continue;

                    // Convert the original XML string to UTF-8 bytes.
                    byte[] originalBytes = Encoding.UTF8.GetBytes(solutionXml.XmlValue);

                    // Compress the bytes using GZip.
                    byte[] compressedBytes;
                    using (MemoryStream compressedStream = new MemoryStream())
                    {
                        using (GZipStream gzip = new GZipStream(compressedStream, CompressionMode.Compress, true))
                        {
                            gzip.Write(originalBytes, 0, originalBytes.Length);
                        }
                        compressedBytes = compressedStream.ToArray();
                    }

                    // Encode the compressed data as Base64 to store it as a string.
                    string compressedBase64 = Convert.ToBase64String(compressedBytes);

                    // Replace the original XML value with the compressed Base64 string.
                    solutionXml.XmlValue = compressedBase64;
                }

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}