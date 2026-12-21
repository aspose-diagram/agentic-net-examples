using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing password‑protected OLE objects
        string inputPath = "input.vsdx";
        // Output Visio file after attempted unlock
        string outputPath = "output.vsdx";
        // Decryption key supplied by the user
        string password = "password";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes to locate OLE (foreign) objects
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Check if the shape contains foreign (OLE) data
                    if (shape.ForeignData != null && shape.ForeignData.ObjectData != null && shape.ForeignData.ObjectData.Length > 0)
                    {
                        // NOTE: Aspose.Diagram does not provide an API to decrypt password‑protected OLE objects.
                        // The closest we can do is to read the existing ObjectData. Decryption would need to be
                        // performed by an external library or custom implementation, which is outside the scope
                        // of Aspose.Diagram. Here we simply retain the original data.

                        byte[] oleData = shape.ForeignData.ObjectData;

                        // Placeholder for decryption logic:
                        // byte[] decryptedData = DecryptOleData(oleData, password);
                        // shape.ForeignData.ObjectData = decryptedData;

                        // Since decryption is not supported, we leave the data unchanged.
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}