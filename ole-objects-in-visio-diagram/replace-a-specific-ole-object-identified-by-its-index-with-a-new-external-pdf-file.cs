using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file, external PDF to embed, and output Visio file.
        string inputPath = "input.vsdx";
        string pdfPath = "newfile.pdf";
        string outputPath = "output.vsdx";

        // Verify that the input files exist.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file does not exist: {pdfPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Define which OLE object to replace (zero‑based index among OLE shapes).
            int targetOleIndex = 0; // change as needed

            // Read the new PDF file into a byte array.
            byte[] pdfData = File.ReadAllBytes(pdfPath);

            // Locate the OLE shape on the first page.
            Aspose.Diagram.Page page = diagram.Pages[0];
            int currentOleCount = 0;
            Aspose.Diagram.Shape? targetShape = null;

            foreach (Aspose.Diagram.Shape shape in page.Shapes)
            {
                // Identify OLE shapes via ForeignData.
                if (shape.ForeignData != null && shape.ForeignData.ObjectData != null && shape.ForeignData.ObjectData.Length > 0)
                {
                    if (currentOleCount == targetOleIndex)
                    {
                        targetShape = shape;
                        break;
                    }
                    currentOleCount++;
                }
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine($"OLE object with index {targetOleIndex} was not found.");
                return;
            }

            // Replace the OLE object's binary data with the new PDF.
            targetShape.ForeignData.ObjectData = pdfData;
            targetShape.ForeignData.ObjectSourceFullName = pdfPath;
            targetShape.ForeignData.ShowAsIcon = BOOL.True;

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}