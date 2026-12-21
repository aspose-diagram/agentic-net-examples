using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output combined Visio file
        string outputPath = "output.vsdx";
        // Temporary folder for EMF files
        string tempFolder = "tempEmf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure temporary folder exists
        Directory.CreateDirectory(tempFolder);

        try
        {
            // Load the source diagram
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                // Create a new empty diagram to hold the combined pages
                using (Diagram combinedDiagram = new Diagram())
                {
                    // Iterate through each page in the source diagram
                    foreach (Page srcPage in sourceDiagram.Pages)
                    {
                        // Iterate through each shape on the current page
                        foreach (Shape srcShape in srcPage.Shapes)
                        {
                            // Skip deleted shapes
                            if (srcShape.Del == BOOL.True)
                                continue;

                            // Build a unique EMF file name for the shape
                            string emfPath = Path.Combine(tempFolder, $"shape_{srcPage.ID}_{srcShape.ID}.emf");

                            // Export the shape to EMF format
                            ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Emf);
                            srcShape.ToImage(emfPath, imgOptions);

                            // Add a new page to the combined diagram for this shape
                            Page newPage = new Page();
                            combinedDiagram.Pages.Add(newPage);

                            // TODO: Import the EMF image as a foreign shape on the new page.
                            // The appropriate method (e.g., ImportForeignImage) is not available in the current API reference.
                            // Once the correct method is identified, it should be used to insert the EMF and obtain the shape ID.
                            // Example (pseudo-code):
                            // long foreignShapeId = newPage.ImportForeignImage(emfPath);
                            // Shape foreignShape = newPage.Shapes.GetShape(foreignShapeId);
                            // Position the shape at the center of the page
                            // double pageWidth = newPage.PageSheet.PageProps.PageWidth.Value;
                            // double pageHeight = newPage.PageSheet.PageProps.PageHeight.Value;
                            // foreignShape.XForm.PinX.Value = pageWidth / 2;
                            // foreignShape.XForm.PinY.Value = pageHeight / 2;
                        }
                    }

                    // Save the combined diagram containing all EMF shapes as separate pages
                    combinedDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}