using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify embedded images (foreign shapes)
                        if (shape.Type == TypeValue.Foreign)
                        {
                            try
                            {
                                // Retrieve the raw image bytes from the shape
                                byte[] imageBytes = shape.ForeignData.Value;

                                // Load the image using Aspose.Drawing
                                using (MemoryStream ms = new MemoryStream(imageBytes))
                                using (Aspose.Drawing.Image img = Aspose.Drawing.Image.FromStream(ms))
                                {
                                    // Get image resolution (DPI)
                                    float horizontalDpi = img.HorizontalResolution;
                                    float verticalDpi = img.VerticalResolution;

                                    // Validate against the minimum 300 DPI requirement
                                    if (horizontalDpi < 300 || verticalDpi < 300)
                                    {
                                        Console.WriteLine($"Low DPI image found: Shape ID {shape.ID} on Page ID {page.ID} - Resolution: {horizontalDpi}x{verticalDpi} DPI");
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                // Handle errors related to image extraction or processing
                                Console.Error.WriteLine($"Error processing image in Shape ID {shape.ID} on Page ID {page.ID}: {ex.Message}");
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Handle errors related to loading the diagram
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
        }
    }
}