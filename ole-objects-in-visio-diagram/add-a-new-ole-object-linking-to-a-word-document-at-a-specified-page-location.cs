using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Word document to embed as OLE object
        string wordPath = "document.docx";
        // Output Visio diagram path
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(wordPath))
        {
            Console.Error.WriteLine($"Word document does not exist: {wordPath}");
            return;
        }

        try
        {
            // Load the source diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Choose the first page (or adjust as needed)
                Page page = diagram.Pages[0];

                // Define location for the OLE object (in inches)
                double pinX = 2.0;
                double pinY = 2.0;

                // Add an OLE Object shape using the built‑in master name "OLE Object"
                long shapeId = page.AddShape(pinX, pinY, "OLE Object", false);

                // Retrieve the newly added shape
                Shape oleShape = page.Shapes.GetShape(shapeId);

                // Read the Word document bytes
                byte[] oleData = File.ReadAllBytes(wordPath);

                // Assign the OLE data to the shape's foreign data
                oleShape.ForeignData.ObjectData = oleData;
                // Set the source file name (used by Visio to identify the linked file)
                oleShape.ForeignData.ObjectSourceFullName = wordPath;

                // Optionally set a caption for the OLE icon
                oleShape.Text.Value.Clear();
                oleShape.Text.Value.Add(new Txt("Embedded Word Document"));

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}