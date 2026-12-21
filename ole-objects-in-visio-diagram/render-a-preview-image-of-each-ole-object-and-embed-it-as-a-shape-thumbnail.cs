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

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages.
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page.
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Aspose.Diagram.Shape shape = page.Shapes[i];

                    // Identify OLE (foreign) objects via ForeignData.
                    if (shape.ForeignData != null &&
                        shape.ForeignData.ObjectData != null &&
                        shape.ForeignData.ObjectData.Length > 0)
                    {
                        // Render a preview image of the OLE object to a memory stream.
                        using (MemoryStream previewStream = new MemoryStream())
                        {
                            shape.ToImage(previewStream, new ImageSaveOptions(SaveFileFormat.Png));
                            // The preview image bytes are available in previewStream.
                            // Embedding the preview as a shape thumbnail is not directly supported
                            // by the Aspose.Diagram API. As a closest alternative, we set the OLE
                            // shape to display as an icon (thumbnail) using the ShowAsIcon property.
                            shape.ForeignData.ShowAsIcon = BOOL.True;
                            // If future API versions expose a direct thumbnail property, the preview
                            // bytes could be assigned there.
                        }
                    }
                }
            }

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}