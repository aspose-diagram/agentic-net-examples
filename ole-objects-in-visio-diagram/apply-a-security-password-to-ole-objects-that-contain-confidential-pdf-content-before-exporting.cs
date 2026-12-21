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
        // Output Visio file after processing.
        string outputPath = "output.vsdx";
        // Password to apply to embedded PDF OLE objects.
        string pdfPassword = "Confidential123";

        // Verify the input file exists.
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
                // Iterate through all pages.
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page.
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes.
                        if (shape.Del == BOOL.True)
                            continue;

                        // Ensure the shape is a foreign (OLE) shape.
                        if (shape.Type != TypeValue.Foreign)
                            continue;

                        // Ensure foreign data exists and is of object type.
                        if (shape.ForeignData == null ||
                            shape.ForeignData.ForeignType != ForeignType.Object ||
                            shape.ForeignData.ObjectData == null ||
                            shape.ForeignData.ObjectData.Length == 0)
                            continue;

                        byte[] oleData = shape.ForeignData.ObjectData;

                        // Simple check for PDF header "%PDF-".
                        if (oleData.Length < 5 ||
                            oleData[0] != (byte)'%' ||
                            oleData[1] != (byte)'P' ||
                            oleData[2] != (byte)'D' ||
                            oleData[3] != (byte)'F')
                        {
                            // Not a PDF, skip.
                            continue;
                        }

                        try
                        {
                            // Load the embedded PDF from the OLE data.
                            using (MemoryStream pdfInput = new MemoryStream(oleData))
                            {
                                // Create Aspose.Pdf.Document using fully qualified name.
                                Aspose.Pdf.Document pdfDoc = new Aspose.Pdf.Document(pdfInput);

                                // Apply password protection to the PDF.
                                pdfDoc.Encrypt(
                                    pdfPassword,                     // user password
                                    pdfPassword,                     // owner password
                                    Aspose.Pdf.Facades.DocumentPrivilege.AllowAll,
                                    Aspose.Pdf.CryptoAlgorithm.RC4x128,
                                    false);                          // usePdf20

                                // Save the encrypted PDF back to a memory stream.
                                using (MemoryStream pdfOutput = new MemoryStream())
                                {
                                    pdfDoc.Save(pdfOutput);
                                    // Replace the OLE object's data with the encrypted PDF bytes.
                                    shape.ForeignData.ObjectData = pdfOutput.ToArray();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            // Log any errors that occur while processing a specific OLE object.
                            Console.Error.WriteLine($"Failed to encrypt embedded PDF in shape ID {shape.ID}: {ex.Message}");
                        }
                    }
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during diagram loading or saving.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}